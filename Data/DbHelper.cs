using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;


namespace PharmaManagement.Data
{
    public static class DbHelper
    {
         //string connectionString = ConfigurationManager.ConnectionStrings["pharmaDB"].ConnectionString;
        private readonly static string connectinString = ConfigurationManager.ConnectionStrings["pharmaDB"].ConnectionString;

        public static SqlConnection GetConnection() => new SqlConnection(connectinString);
        public static DataTable ExecuteSelectCommand(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);

                }
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    conn.Open();
                   da.Fill(dt);
                    return dt;
                }
            }
        }
        public static int ExecuteNonQuery(string query, SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query,conn))
                {

                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteNonQuery();

                }
            }
        }
        public static Object ExecuteScalar(string query, SqlParameter[]parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {

                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteScalar();

                }
            }

        }
    }
}

   