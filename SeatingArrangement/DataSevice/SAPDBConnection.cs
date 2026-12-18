using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System;
using System.Drawing;
using System.Web.UI.WebControls.WebParts;
using DocumentFormat.OpenXml.Office.Word;
using DocumentFormat.OpenXml.Spreadsheet;

namespace SeatingArrangement.DataService
{
    public class SAPDBConnection
    {
        private readonly string ConnStr;
        public SAPDBConnection()
        {
            ConnStr = ConfigurationManager.ConnectionStrings["SAPConn"].ToString();
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(ConnStr);
        }

        // get data , sp returns one table
        public DataTable ExecuteReader(string SP_Name, List<SqlParameter> _param = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConnStr))
            {
                SqlCommand cmd = new SqlCommand(SP_Name, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                if (_param != null)
                    cmd.Parameters.AddRange(_param.ToArray());
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        // post data
        public int ExecuteNonQuery(string SpName, List<SqlParameter> _param)
        {
            int res = 0;
            using (SqlConnection conn = new SqlConnection(ConnStr))
            {
                SqlCommand cmd = new SqlCommand(SpName, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                if (_param != null)
                    cmd.Parameters.AddRange(_param.ToArray());
                conn.Open();
                res = cmd.ExecuteNonQuery();
                conn.Close();
            }
            return res;
        }

        public long ExecuteScalar(string SpName, List<SqlParameter> _param)
        {
            long res = 0;
            using (SqlConnection conn = new SqlConnection(ConnStr))
            {
                SqlCommand cmd = new SqlCommand(SpName, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                if (_param != null)
                    cmd.Parameters.AddRange(_param.ToArray());
                conn.Open();
                res = Convert.ToInt64(cmd.ExecuteScalar());
                conn.Close();
            }
            return res;
        }
        
        public string ExecuteScalarString(string SpName, List<SqlParameter> _param)
        {
            string value = "";
            using (SqlConnection dbcon = new SqlConnection(ConnStr))
            {
                SqlCommand dbcmd = new SqlCommand(SpName, dbcon);
                dbcmd.CommandType = CommandType.StoredProcedure;

                // Add the parameters from the list to the command
                dbcmd.Parameters.AddRange(_param.ToArray());

                try
                {
                    dbcon.Open(); // Open the connection here

                    var val = dbcmd.ExecuteScalar();
                    value = val != null ? val.ToString() : "";
                }
                catch
                {
                    value = "";
                }
                finally
                {
                    dbcon.Close(); // Ensure the connection is closed in the finally block
                }
            }
            return value;
        }

   
        // post data with transaction
        public long ExecuteScalar(SqlConnection conn, SqlTransaction sqlTrans, string SpName, List<SqlParameter> _param)
        {
            long res = 0;
            SqlCommand cmd = new SqlCommand(SpName, conn);
            if (sqlTrans != null)
                cmd.Transaction = sqlTrans;
            cmd.CommandType = CommandType.StoredProcedure;
            if (_param != null)
                cmd.Parameters.AddRange(_param.ToArray());
            res = Convert.ToInt64(cmd.ExecuteScalar());
            return res;
        }

        // get data and sp returns more then one
        public DataSet ExecuteReaderds(string SP_Name, List<SqlParameter> _param = null)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(ConnStr))
            {
                SqlCommand cmd = new SqlCommand(SP_Name, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                if (_param != null)
                    cmd.Parameters.AddRange(_param.ToArray());
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
            }
            return ds;
        }
    }
}