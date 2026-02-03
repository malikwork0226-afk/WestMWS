using System;
using System.Configuration;
using System.Data;
using Oracle.DataAccess.Client;

namespace WestMWS.Helpers
{
    public class DbHelper
    {
        private static readonly string ConnectionString =
            ConfigurationManager.ConnectionStrings["OracleConnection"]?.ConnectionString
            ?? throw new ConfigurationErrorsException("Connection string not found!");

        /// <summary>
        /// الحصول على اتصال جديد بقاعدة البيانات
        /// </summary>
        public static OracleConnection GetConnection()
        {
            return new OracleConnection(ConnectionString);
        }

        /// <summary>
        /// تنفيذ استعلام SELECT وإرجاع DataTable
        /// </summary>
        public static DataTable ExecuteQuery(string query, OracleParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (OracleConnection conn = GetConnection())
                {
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.CommandType = CommandType.Text;

                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        conn.Open();

                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                throw new Exception($"خطأ في قاعدة البيانات (Oracle): {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في تنفيذ الاستعلام: {ex.Message}", ex);
            }

            return dt;
        }

        /// <summary>
        /// تنفيذ استعلام INSERT أو UPDATE أو DELETE
        /// </summary>
        public static int ExecuteNonQuery(string query, OracleParameter[] parameters = null)
        {
            int result = 0;
            try
            {
                using (OracleConnection conn = GetConnection())
                {
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.CommandType = CommandType.Text;

                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        conn.Open();
                        result = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (OracleException ex)
            {
                throw new Exception($"خطأ في قاعدة البيانات (Oracle): {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في تنفيذ العملية: {ex.Message}", ex);
            }

            return result;
        }

        /// <summary>
        /// تنفيذ استعلام وإرجاع قيمة واحدة (مثل COUNT, MAX, إلخ)
        /// </summary>
        public static object ExecuteScalar(string query, OracleParameter[] parameters = null)
        {
            object result = null;
            try
            {
                using (OracleConnection conn = GetConnection())
                {
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.CommandType = CommandType.Text;

                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        conn.Open();
                        result = cmd.ExecuteScalar();
                    }
                }
            }
            catch (OracleException ex)
            {
                throw new Exception($"خطأ في قاعدة البيانات (Oracle): {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في تنفيذ الاستعلام: {ex.Message}", ex);
            }

            return result;
        }

        /// <summary>
        /// الحصول على الـ DataReader للاستعلامات الكبيرة
        /// </summary>
        public static OracleDataReader ExecuteReader(string query, OracleParameter[] parameters = null)
        {
            OracleDataReader reader = null;
            try
            {
                OracleConnection conn = GetConnection();
                using (OracleCommand cmd = new OracleCommand(query, conn))
                {
                    cmd.CommandType = CommandType.Text;

                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    conn.Open();
                    reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                }
            }
            catch (OracleException ex)
            {
                throw new Exception($"خطأ في قاعدة البيانات (Oracle): {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في تنفيذ الاستعلام: {ex.Message}", ex);
            }

            return reader;
        }

        /// <summary>
        /// اختبار الاتصال بقاعدة البيانات
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using (OracleConnection conn = GetConnection())
                {
                    conn.Open();
                    return conn.State == ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
