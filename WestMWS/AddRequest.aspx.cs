using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Services;
using System.Web.UI;
using WestMWS.Helpers;

namespace WestMWS
{
    public partial class AddRequest : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!SessionHelper.IsUserLoggedIn())
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                PopulateUserData();
                LoadDepartments();
                txtRequestDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            }
        }

        private void PopulateUserData()
        {
            int userId = SessionHelper.GetUserId();
            // ✅ غيّرنا PHONE إلى اسم العمود الصحيح
            string query = "SELECT FULL_NAME, EMAIL FROM USERS WHERE USER_ID = :userId";
            OracleParameter[] parameters = { new OracleParameter(":userId", userId) };

            DataTable dt = DbHelper.ExecuteQuery(query, parameters);
            if (dt != null && dt.Rows.Count > 0)
            {
                txtUserName.Text = dt.Rows[0]["FULL_NAME"].ToString();
                //txtEmail.Text = dt.Rows[0]["EMAIL"]?.ToString() ?? "";
                // إذا لم تريد استخدام الهاتف، اتركه فارغاً
                txtPhone.Text = "";
            }
        }


        private void LoadDepartments()
        {
            string query = "SELECT DEPT_ID, DEPT_NAME FROM DEPARTMENTS ORDER BY DEPT_NAME";
            DataTable dt = DbHelper.ExecuteQuery(query);

            ddlDepartment.DataSource = dt;
            ddlDepartment.DataTextField = "DEPT_NAME";
            ddlDepartment.DataValueField = "DEPT_ID";
            ddlDepartment.DataBind();
            ddlDepartment.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- اختر الإدارة --", ""));
        }

        [WebMethod]
        public static string GetModelsByDeviceType(string deviceType)
        {
            try
            {
                string query = "SELECT MODEL_NAME FROM DEVICE_MODELS WHERE DEVICE_TYPE = :deviceType ORDER BY MODEL_NAME";
                OracleParameter[] parameters = { new OracleParameter(":deviceType", deviceType) };

                DataTable dt = DbHelper.ExecuteQuery(query, parameters);
                List<string> models = new List<string>();

                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        models.Add(row["MODEL_NAME"].ToString());
                    }
                }

                var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                return serializer.Serialize(models);
            }
            catch
            {
                return "[]";
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateForm()) return;

                int requestId = InsertMaintenanceRequest();

                if (requestId > 0)
                {
                    ShowMessage($"✅ تم إضافة الطلب بنجاح! رقم الطلب: {requestId}", true);
                    ClearForm();
                }
                else
                {
                    ShowMessage("❌ حدث خطأ في إضافة الطلب", false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"❌ خطأ: {ex.Message}", false);
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrEmpty(ddlModel.SelectedValue))
            {
                ShowMessage("❌ الرجاء اختيار موديل الجهاز", false);
                return false;
            }
            if (string.IsNullOrEmpty(txtDescription.Text.Trim()))
            {
                ShowMessage("❌ الرجاء إدخال وصف المشكلة", false);
                return false;
            }
            if (string.IsNullOrEmpty(ddlPriority.SelectedValue))
            {
                ShowMessage("❌ الرجاء اختيار الأولوية", false);
                return false;
            }
            return true;
        }

        private int InsertMaintenanceRequest()
        {
            int userId = SessionHelper.GetUserId();
            int deptId = int.Parse(ddlDepartment.SelectedValue);

            string query = @"
                INSERT INTO MAINTENANCE_REQUESTS 
                (USER_ID, DEPT_ID, OWNER_NAME, PHONE, EMAIL, DEVICE_TYPE, MODEL, 
                 SERIAL_NUMBER, ASSET_NUMBER, DESCRIPTION, PRIORITY, REQUEST_DATE, 
                 STATUS_ID, CREATED_DATE, CREATED_BY)
                VALUES (:userId, :deptId, :ownerName, :phone, :email, :deviceType, :model,
                        :serialNumber, :assetNumber, :description, :priority, :requestDate,
                        1, SYSDATE, :userId)
                RETURNING REQUEST_ID INTO :requestId";

            OracleParameter[] parameters = {
                new OracleParameter(":userId", userId),
                new OracleParameter(":deptId", deptId),
                new OracleParameter(":ownerName", txtUserName.Text),
                new OracleParameter(":phone", txtPhone.Text),
                new OracleParameter(":email", txtEmail.Text ?? (object)DBNull.Value),
                new OracleParameter(":deviceType", hdnDeviceType.Value),
                new OracleParameter(":model", ddlModel.SelectedValue),
                new OracleParameter(":serialNumber", txtSerialNumber.Text ?? (object)DBNull.Value),
                new OracleParameter(":assetNumber", txtAssetNumber.Text ?? (object)DBNull.Value),
                new OracleParameter(":description", txtDescription.Text),
                new OracleParameter(":priority", ddlPriority.SelectedValue),
                new OracleParameter(":requestDate", DateTime.Now),
                // ✅ صحيح الآن
                new OracleParameter(":requestId", OracleDbType.Int32, ParameterDirection.Output)
            };

            DbHelper.ExecuteNonQuery(query, parameters);
            return parameters[parameters.Length - 1].Value != DBNull.Value ?
                   int.Parse(parameters[parameters.Length - 1].Value.ToString()) : 0;
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // ✅ أضفنا هذه الدالة
        private void ClearForm()
        {
            hdnDeviceType.Value = "";
            ddlModel.SelectedIndex = 0;
            txtSerialNumber.Text = "";
            txtAssetNumber.Text = "";
            txtDescription.Text = "";
            ddlPriority.SelectedIndex = 0;
            txtDescription.Focus();
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            pnlMessage.Visible = true;
            lblMessage.Text = message;
            pnlMessage.CssClass = isSuccess ? "alert alert-success" : "alert alert-danger";
        }
    }
}
