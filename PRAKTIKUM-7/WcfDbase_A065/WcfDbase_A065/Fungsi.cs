using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace WcfDbase_A065
{
	public class Fungsi
	{
		static SqlConnection conn;
		static SqlDataAdapter sdaUser;
		static DataSet dsUser;

		public static DataSet dataGrid(string query, string table)
		{
			conn = Koneksi.Conn;
			sdaUser = new SqlDataAdapter(query, conn);
			dsUser = new DataSet();
			try
			{
				conn.Open();
				sdaUser.Fill(dsUser, table);
				return dsUser;
			} catch (SqlException ex)
			{
				throw ex;
			} finally
			{
				conn.Close();
			}
		}
	}
}