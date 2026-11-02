using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Security.Cryptography;
using System.Text;

namespace WebForms_Campus_Lost_Found.Helpers
{
    public static class DbHelper
    {
        // I read my connection string from Web.config using the name LostFoundConn
        private static string ConnString
        {
            get { return ConfigurationManager.ConnectionStrings["LostFoundConn"].ConnectionString; }
        }

        // I use this for SELECT. It gives back a table of rows.
        // The parameters go in the same order as the @ marks in my SQL.
        public static DataTable GetData(string sql, string[] paramNames, params object[] values)
        {
            using (OleDbConnection conn = new OleDbConnection(ConnString))
            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            {
                AddParameters(cmd, paramNames, values);
                DataTable table = new DataTable();
                OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                adapter.Fill(table);   // Fill opens and closes the connection for me
                return table;
            }
        }

        // I use this for INSERT, UPDATE and DELETE. It gives back how many rows changed.
        public static int ExecuteNonQuery(string sql, string[] paramNames, params object[] values)
        {
            using (OleDbConnection conn = new OleDbConnection(ConnString))
            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            {
                AddParameters(cmd, paramNames, values);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // I add each value as a parameter. This stops SQL injection.
        // OleDb needs them in the same order as the @ marks.
        private static void AddParameters(OleDbCommand cmd, string[] paramNames, object[] values)
        {
            for (int i = 0; i < values.Length; i++)
            {
                cmd.Parameters.AddWithValue(paramNames[i], values[i] ?? DBNull.Value);
            }
        }
        public static string HashPassword(string password)
        {
            return System.Web.Security.FormsAuthentication
                .HashPasswordForStoringInConfigFile(password, "SHA1");
        }
    }
}