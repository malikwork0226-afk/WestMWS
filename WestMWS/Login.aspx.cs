using System;
using System.Data;
using System.Web.Security;
using System.Web.UI;
using Oracle.DataAccess.Client;
using WestMWS.Helpers;

namespace WestMWS
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // إذا كان المستخدم مسجل دخول، توجيهه للصفحة الرئيسية
                if (User.Identity.IsAuthenticated)
                {
                    Response.Redirect("~/Dashboard.aspx");
                }

                // اختبار الاتصال بقاعدة البيانات
                if (!DbHelper.TestConnection())
                {
                    ShowMessage("⚠️ خطأ في الاتصال بقاعدة البيانات!", false);
                    btnLogin.Enabled = false;
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text.Trim();

                // التحقق من المدخلات
                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    ShowMessage("❌ يرجى إدخال اسم المستخدم وكلمة المرور", false);
                    return;
                }

                // التحقق من أن اسم المستخدم ليس فارغ جداً
                if (username.Length < 3)
                {
                    ShowMessage("❌ اسم المستخدم يجب أن يكون 3 أحرف على الأقل", false);
                    return;
                }

                // التحقق من بيانات الدخول
                DataTable dt = AuthenticateUser(username, password);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    int userId = Convert.ToInt32(row["USER_ID"]);
                    string fullName = row["FULL_NAME"].ToString();
                    string userRole = row["USER_ROLE"].ToString();
                    int isActive = Convert.ToInt32(row["IS_ACTIVE"]);

                    // التحقق من أن الحساب نشط
                    if (isActive == 0)
                    {
                        ShowMessage("❌ هذا الحساب معطل. يرجى التواصل مع الإدارة.", false);
                        return;
                    }

                    // حفظ معلومات المستخدم في الـ Session
                    SessionHelper.SetUserSession(userId, username, fullName, userRole);

                    // إنشاء Forms Authentication Cookie
                    FormsAuthentication.SetAuthCookie(username, false);

                    // تسجيل نشاط المستخدم
                    LogUserActivity(userId, "تسجيل دخول");

                    // عرض رسالة نجاح قبل التوجيه (اختياري)
                    ShowMessage($"✅ مرحباً {fullName}! جاري التوجيه...", true);

                    // التوجيه للصفحة الرئيسية بعد تأخير بسيط
                    System.Threading.Thread.Sleep(500);
                    Response.Redirect("~/Dashboard.aspx");
                }
                else
                {
                    // لا تظهر معلومات تفصيلية لأسباب أمان
                    ShowMessage("❌ بيانات الدخول غير صحيحة", false);

                    // اختياري: تسجيل محاولة دخول فاشلة
                    LogFailedLoginAttempt(username);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"❌ حدث خطأ: {ex.Message}", false);
                System.Diagnostics.Debug.WriteLine($"Login Error: {ex.StackTrace}");
            }
        }

        /// <summary>
        /// التحقق من بيانات الدخول في قاعدة البيانات
        /// </summary>
        private DataTable AuthenticateUser(string username, string password)
        {
            try
            {
                // حساب Hash كلمة المرور
                string hashedPassword = SecurityHelper.HashPassword(password);

                // الاستعلام: البحث عن المستخدم النشط فقط
                string query = @"
                    SELECT USER_ID, USERNAME, FULL_NAME, USER_ROLE, IS_ACTIVE, PASSWORD_HASH
                    FROM USERS 
                    WHERE UPPER(USERNAME) = UPPER(:username) 
                    AND IS_ACTIVE = 1";

                OracleParameter[] parameters = {
                    new OracleParameter(":username", OracleDbType.Varchar2) { Value = username }
                };

                DataTable dt = DbHelper.ExecuteQuery(query, parameters);

                // التحقق من كلمة المرور محلياً (آمن أكثر)
                if (dt != null && dt.Rows.Count > 0)
                {
                    string storedHash = dt.Rows[0]["PASSWORD_HASH"].ToString();

                    // قارن Hash المدخل مع المخزن
                    if (SecurityHelper.VerifyPassword(password, storedHash))
                    {
                        // أزل عمود PASSWORD_HASH من النتيجة للأمان
                        dt.Columns.Remove("PASSWORD_HASH");
                        return dt;
                    }
                    else
                    {
                        // كلمة المرور خاطئة
                        return null;
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في التحقق من بيانات الدخول: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// تسجيل محاولة دخول ناجحة
        /// </summary>
        private void LogUserActivity(int userId, string activity)
        {
            try
            {
                string query = @"
                    INSERT INTO USER_ACTIVITY_LOG (USER_ID, ACTIVITY, ACTIVITY_DATE, IP_ADDRESS)
                    VALUES (:userId, :activity, SYSDATE, :ipAddress)";

                OracleParameter[] parameters = {
                    new OracleParameter(":userId", userId),
                    new OracleParameter(":activity", activity),
                    new OracleParameter(":ipAddress", GetClientIP())
                };

                DbHelper.ExecuteNonQuery(query, parameters);
            }
            catch (Exception ex)
            {
                // لا توقف العملية بسبب فشل التسجيل
                System.Diagnostics.Debug.WriteLine($"خطأ في تسجيل النشاط: {ex.Message}");
            }
        }

        /// <summary>
        /// تسجيل محاولات دخول فاشلة
        /// </summary>
        private void LogFailedLoginAttempt(string username)
        {
            try
            {
                string query = @"
                    INSERT INTO FAILED_LOGIN_LOG (USERNAME, ATTEMPT_DATE, IP_ADDRESS)
                    VALUES (:username, SYSDATE, :ipAddress)";

                OracleParameter[] parameters = {
                    new OracleParameter(":username", username),
                    new OracleParameter(":ipAddress", GetClientIP())
                };

                DbHelper.ExecuteNonQuery(query, parameters);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطأ في تسجيل محاولة الدخول الفاشلة: {ex.Message}");
            }
        }

        /// <summary>
        /// الحصول على عنوان IP للعميل
        /// </summary>
        private string GetClientIP()
        {
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (string.IsNullOrEmpty(ip))
            {
                ip = Request.ServerVariables["REMOTE_ADDR"];
            }
            return ip ?? "Unknown";
        }

        /// <summary>
        /// عرض رسالة للمستخدم
        /// </summary>
        private void ShowMessage(string message, bool isSuccess)
        {
            pnlMessage.Visible = true;
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "alert alert-success" : "alert alert-error";
        }
    }
}
