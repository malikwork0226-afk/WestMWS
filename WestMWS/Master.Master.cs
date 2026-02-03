using System;
using System.Web.UI;
using WestMWS.Helpers;

namespace WestMWS
{
    public partial class Master : MasterPage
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

                // تعبئة معلومات المستخدم
                PopulateUserInfo();

                // عرض/إخفاء قائمة الإدارة حسب صلاحيات المستخدم
                pnlAdminMenu.Visible = SessionHelper.IsAdmin();
            }
        }

        private void PopulateUserInfo()
        {
            lblUsername.Text = SessionHelper.GetFullName();

            string role = SessionHelper.GetUserRole();
            if (role.Equals("ADMIN", StringComparison.OrdinalIgnoreCase))
            {
                lblRole.Text = "👤 مسؤول النظام";
            }
            else if (role.Equals("TECHNICIAN", StringComparison.OrdinalIgnoreCase))
            {
                lblRole.Text = "🔧 فني صيانة";
            }
            else
            {
                lblRole.Text = role;
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            SessionHelper.ClearSession();
            System.Web.Security.FormsAuthentication.SignOut();
            Response.Redirect("~/Login.aspx");
        }
    }
}
