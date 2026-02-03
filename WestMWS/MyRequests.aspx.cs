using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.DataAccess.Client;
using WestMWS.Helpers;

namespace WestMWS
{
    public partial class MyRequests : Page
    {
        private const int PAGE_SIZE = 10;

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

                LoadRequests();
            }
        }

        /// <summary>
        /// تحميل الطلبات
        /// </summary>
        private void LoadRequests()
        {
            try
            {
                int userId = SessionHelper.GetUserId();
                int pageIndex = GetPageIndex();

                // بناء استعلام البحث
                string whereClause = $"WHERE MR.USER_ID = {userId}";

                // تصفية حسب الحالة
                if (!string.IsNullOrEmpty(ddlStatusFilter.SelectedValue))
                {
                    whereClause += $" AND MS.STATUS_NAME = '{ddlStatusFilter.SelectedValue}'";
                }

                // تصفية حسب نوع الجهاز
                if (!string.IsNullOrEmpty(ddlDeviceFilter.SelectedValue))
                {
                    whereClause += $" AND MR.DEVICE_TYPE = '{ddlDeviceFilter.SelectedValue}'";
                }

                // البحث برقم الطلب
                if (!string.IsNullOrEmpty(txtSearchRequest.Text.Trim()))
                {
                    whereClause += $" AND MR.REQUEST_ID = {int.Parse(txtSearchRequest.Text.Trim())}";
                }

                // الحصول على العدد الإجمالي
                string countQuery = $@"SELECT COUNT(*) as TOTAL FROM MAINTENANCE_REQUESTS MR
                                       LEFT JOIN MAINTENANCE_STATUSES MS ON MR.STATUS_ID = MS.STATUS_ID
                                       {whereClause}";

                DataTable countResult = DbHelper.ExecuteQuery(countQuery);
                int totalRecords = int.Parse(countResult.Rows[0]["TOTAL"].ToString());

                // الحصول على البيانات مع الترقيم
                string query = $@"
                    WITH PAGINATED_REQUESTS AS (
                        SELECT MR.REQUEST_ID, MR.OWNER_NAME, D.DEPT_NAME, MR.DEVICE_TYPE, 
                               MS.STATUS_NAME, MR.CREATED_DATE, MR.PROBLEM_DESCRIPTION, 
                               MR.PRIORITY, MR.STATUS_ID,
                               ROW_NUMBER() OVER (ORDER BY MR.CREATED_DATE DESC) as ROW_NUM
                        FROM MAINTENANCE_REQUESTS MR
                        LEFT JOIN DEPARTMENTS D ON MR.DEPT_ID = D.DEPT_ID
                        LEFT JOIN MAINTENANCE_STATUSES MS ON MR.STATUS_ID = MS.STATUS_ID
                        {whereClause}
                    )
                    SELECT * FROM PAGINATED_REQUESTS
                    WHERE ROW_NUM BETWEEN {(pageIndex - 1) * PAGE_SIZE + 1} AND {pageIndex * PAGE_SIZE}
                    ORDER BY ROW_NUM";

                DataTable dt = DbHelper.ExecuteQuery(query);

                if (dt.Rows.Count > 0)
                {
                    rptRequests.DataSource = dt;
                    rptRequests.DataBind();
                    pnlRequests.Visible = true;
                    pnlEmpty.Visible = false;

                    // إعداد الترقيم
                    SetupPagination(totalRecords, pageIndex);
                }
                else
                {
                    pnlRequests.Visible = false;
                    pnlEmpty.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"❌ خطأ في تحميل الطلبات: {ex.Message}", false);
                pnlEmpty.Visible = true;
            }
        }

        /// <summary>
        /// إعداد الترقيم
        /// </summary>
        private void SetupPagination(int totalRecords, int currentPage)
        {
            int totalPages = (int)Math.Ceiling((double)totalRecords / PAGE_SIZE);

            if (totalPages > 1)
            {
                paginationContainer.Visible = true;

                // إنشاء أزرار الصفحات
                List<int> pages = new List<int>();
                for (int i = 1; i <= totalPages; i++)
                {
                    pages.Add(i);
                }

                rptPages.DataSource = pages;
                rptPages.DataBind();

                // تفعيل/تعطيل أزرار التنقل
                lbFirst.Enabled = currentPage > 1;
                lbPrevious.Enabled = currentPage > 1;
                lbNext.Enabled = currentPage < totalPages;
                lbLast.Enabled = currentPage < totalPages;
            }
            else
            {
                paginationContainer.Visible = false;
            }
        }

        /// <summary>
        /// الحصول على رقم الصفحة الحالية
        /// </summary>
        private int GetPageIndex()
        {
            if (int.TryParse(Request.QueryString["page"], out int page) && page > 0)
            {
                return page;
            }
            return 1;
        }

        /// <summary>
        /// الحصول على فئة CSS لحالة الطلب
        /// </summary>
        public string GetStatusCSSClass(string status)
        {
            switch (status.ToLower())
            {
                case "قيد الانتظار":
                case "pending":
                    return "pending";
                case "قيد المعالجة":
                case "in_progress":
                    return "in-progress";
                case "مكتملة":
                case "completed":
                    return "completed";
                case "ملغاة":
                case "failed":
                    return "failed";
                default:
                    return "pending";
            }
        }

        /// <summary>
        /// الحصول على نص الأولوية
        /// </summary>
        public string GetPriorityText(string priority)
        {
            switch (priority)
            {
                case "1":
                    return "🔴 عاجل جداً";
                case "2":
                    return "🟠 عاجل";
                case "3":
                    return "🟡 عادي";
                case "4":
                    return "🟢 منخفض";
                default:
                    return "عادي";
            }
        }


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadRequests();
        }

        protected void lbCancel_Command(object sender, CommandEventArgs e)
        {
            try
            {
                int requestId = int.Parse(e.CommandArgument.ToString());

                string query = @"UPDATE MAINTENANCE_REQUESTS 
                               SET STATUS_ID = (SELECT STATUS_ID FROM MAINTENANCE_STATUSES WHERE STATUS_NAME = 'ملغاة'),
                                   MODIFIED_DATE = SYSDATE
                               WHERE REQUEST_ID = :requestId";

                OracleParameter[] parameters = {
                    new OracleParameter(":requestId", requestId)
                };

                DbHelper.ExecuteNonQuery(query, parameters);

                ShowMessage("✅ تم إلغاء الطلب بنجاح", true);
                LoadRequests();
            }
            catch (Exception ex)
            {
                ShowMessage($"❌ خطأ في إلغاء الطلب: {ex.Message}", false);
            }
        }

        protected void rptRequests_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                DataRowView drv = (DataRowView)e.Item.DataItem;
                int statusId = int.Parse(drv["STATUS_ID"].ToString());

                // إخفاء زر الإلغاء إذا كان الطلب مكتملاً أو ملغاً
                LinkButton lbCancel = (LinkButton)e.Item.FindControl("lbCancel");
                if (statusId == 3 || statusId == 4) // 3 = مكتمل، 4 = ملغى
                {
                    lbCancel.Visible = false;
                }
            }
        }

        protected void PaginationButton_Click(object sender, EventArgs e)
        {
            int currentPage = GetPageIndex();
            LinkButton lb = (LinkButton)sender;

            switch (lb.CommandName)
            {
                case "First":
                    Response.Redirect("MyRequests.aspx?page=1");
                    break;
                case "Previous":
                    Response.Redirect($"MyRequests.aspx?page={currentPage - 1}");
                    break;
                case "Next":
                    Response.Redirect($"MyRequests.aspx?page={currentPage + 1}");
                    break;
                case "Last":
                    // الحصول على آخر صفحة (يتم حسابها)
                    int lastPage = GetLastPage();
                    Response.Redirect($"MyRequests.aspx?page={lastPage}");
                    break;
            }
        }

        protected void PageButton_Click(object sender, EventArgs e)
        {
            LinkButton lb = (LinkButton)sender;
            int pageNumber = int.Parse(lb.CommandArgument);
            Response.Redirect($"MyRequests.aspx?page={pageNumber}");
        }

        private int GetLastPage()
        {
            try
            {
                int userId = SessionHelper.GetUserId();
                string query = $"SELECT COUNT(*) as TOTAL FROM MAINTENANCE_REQUESTS WHERE USER_ID = {userId}";
                DataTable dt = DbHelper.ExecuteQuery(query);
                int totalRecords = int.Parse(dt.Rows[0]["TOTAL"].ToString());
                return (int)Math.Ceiling((double)totalRecords / PAGE_SIZE);
            }
            catch
            {
                return 1;
            }
        }

        /// <summary>
        /// عرض رسالة للمستخدم
        /// </summary>
        private void ShowMessage(string message, bool isSuccess)
        {
            pnlMessage.Visible = true;
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "alert alert-success" : "alert alert-danger";
        }
    }
}
