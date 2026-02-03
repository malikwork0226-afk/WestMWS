using System;
using System.Web;

namespace WestMWS.Helpers
{
    /// <summary>
    /// مساعد إدارة الـ Session
    /// </summary>
    public class SessionHelper
    {
        public const string SESSION_USER_ID = "UserId";
        public const string SESSION_USERNAME = "Username";
        public const string SESSION_FULL_NAME = "FullName";
        public const string SESSION_USER_ROLE = "UserRole";

        /// <summary>
        /// حفظ معلومات المستخدم في الـ Session
        /// </summary>
        public static void SetUserSession(int userId, string username, string fullName, string userRole)
        {
            HttpContext.Current.Session[SESSION_USER_ID] = userId;
            HttpContext.Current.Session[SESSION_USERNAME] = username;
            HttpContext.Current.Session[SESSION_FULL_NAME] = fullName;
            HttpContext.Current.Session[SESSION_USER_ROLE] = userRole;
        }

        /// <summary>
        /// الحصول على معرف المستخدم من الـ Session
        /// </summary>
        public static int GetUserId()
        {
            object userId = HttpContext.Current?.Session?[SESSION_USER_ID];
            return userId != null ? Convert.ToInt32(userId) : 0;
        }

        /// <summary>
        /// الحصول على اسم المستخدم من الـ Session
        /// </summary>
        public static string GetUsername()
        {
            return HttpContext.Current?.Session?[SESSION_USERNAME]?.ToString() ?? string.Empty;
        }

        /// <summary>
        /// الحصول على الاسم الكامل من الـ Session
        /// </summary>
        public static string GetFullName()
        {
            return HttpContext.Current?.Session?[SESSION_FULL_NAME]?.ToString() ?? string.Empty;
        }

        /// <summary>
        /// الحصول على دور المستخدم من الـ Session
        /// </summary>
        public static string GetUserRole()
        {
            return HttpContext.Current?.Session?[SESSION_USER_ROLE]?.ToString() ?? string.Empty;
        }

        /// <summary>
        /// التحقق من أن المستخدم أدمن
        /// </summary>
        public static bool IsAdmin()
        {
            return GetUserRole().Equals("ADMIN", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// التحقق من أن المستخدم فني
        /// </summary>
        public static bool IsTechnician()
        {
            return GetUserRole().Equals("TECHNICIAN", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// حذف جميع بيانات الـ Session
        /// </summary>
        public static void ClearSession()
        {
            HttpContext.Current?.Session?.Clear();
        }

        /// <summary>
        /// التحقق من أن المستخدم مسجل دخول
        /// </summary>
        public static bool IsUserLoggedIn()
        {
            return GetUserId() > 0;
        }
        /// <summary>
        /// التحقق من تسجيل الدخول
        /// </summary>
        
        /// <summary>
        /// الحصول على معرف المستخدم
        /// </summary>
        

        /// <summary>
        /// الحصول على اسم المستخدم
        /// </summary>
        public static string GetUserName()
        {
            if (System.Web.HttpContext.Current.Session["UserName"] != null)
            {
                return System.Web.HttpContext.Current.Session["UserName"].ToString();
            }
            return string.Empty;
        }

        /// <summary>
        /// تعيين بيانات الجلسة
        /// </summary>
        public static void SetSession(int userId, string userName)
        {
            System.Web.HttpContext.Current.Session["UserID"] = userId;
            System.Web.HttpContext.Current.Session["UserName"] = userName;
        }

        /// <summary>
        /// مسح الجلسة
        /// </summary>
       
    }
}
