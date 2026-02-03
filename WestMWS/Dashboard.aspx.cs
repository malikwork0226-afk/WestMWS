using System;
using System.Data;
using System.Web.UI.WebControls;
using Oracle.DataAccess.Client;
using WestMWS.Helpers;

namespace WestMWS
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // التحقق من تسجيل الدخول
                if (!SessionHelper.IsUserLoggedIn())
                {
                    Response.Redirect("~/Login.aspx");
                    return;
                }

                LoadStatistics();
                LoadRecentRequests();
            }
        }

        /// <summary>
        /// تحميل الإحصائيات
        /// </summary>
        private void LoadStatistics()
        {
            try
            {
                string query = @"
                    SELECT 
                        COUNT(*) as TOTAL_REQUESTS,
                        SUM(CASE WHEN IS_COMPLETED = 0 THEN 1 ELSE 0 END) as PENDING_REQUESTS,
                        SUM(CASE WHEN IS_COMPLETED = 1 THEN 1 ELSE 0 END) as COMPLETED_REQUESTS,
                        SUM(CASE WHEN TRUNC(SYSDATE) - TRUNC(CREATED_DATE) > 7 AND IS_COMPLETED = 0 THEN 1 ELSE 0 END) as FAILED_REQUESTS
                    FROM MAINTENANCE_REQUESTS";

                DataTable dt = DbHelper.ExecuteQuery(query);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    lblTotalRequests.Text = row["TOTAL_REQUESTS"].ToString();
                    lblPendingRequests.Text = row["PENDING_REQUESTS"].ToString() ?? "0";
                    lblCompletedRequests.Text = row["COMPLETED_REQUESTS"].ToString() ?? "0";
                    lblFailedRequests.Text = row["FAILED_REQUESTS"].ToString() ?? "0";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطأ في تحميل الإحصائيات: {ex.Message}");
            }
        }

        /// <summary>
        /// تحميل آخر الطلبات
        /// </summary>
        private void LoadRecentRequests()
        {
            try
            {
                string query = @"
                    SELECT 
                        MR.REQUEST_ID,
                        MR.OWNER_NAME,
                        D.DEPT_NAME,
                        DM.DEVICE_TYPE,
                        MS.STATUS_NAME,
                        MR.CREATED_DATE
                    FROM MAINTENANCE_REQUESTS MR
                    LEFT JOIN DEPARTMENTS D ON MR.DEPT_ID = D.DEPT_ID
                    LEFT JOIN DEVICE_MODELS DM ON MR.MODEL_ID = DM.MODEL_ID
                    LEFT JOIN MAINTENANCE_STATUSES MS ON MR.STATUS_ID = MS.STATUS_ID
                    ORDER BY MR.CREATED_DATE DESC
                    FETCH FIRST 10 ROWS ONLY";

                DataTable dt = DbHelper.ExecuteQuery(query);
                gvRecentRequests.DataSource = dt;
                gvRecentRequests.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطأ في تحميل الطلبات: {ex.Message}");
            }
        }

        protected void gvRecentRequests_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvRecentRequests.PageIndex = e.NewPageIndex;
            LoadRecentRequests();
        }
    }
}
