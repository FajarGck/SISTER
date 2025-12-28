using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace WcfDbase_A065
{
	public class Koneksi
	{
		static string conn;
		public static SqlConnection Conn
		{
			get
			{
				return new SqlConnection(conn);
			}
		}

		static Koneksi()
		{
            string connStr = "server=.\\SQLEXPRESS; database=pegawai_A065; integrated security=true";

            conn = connStr;
		}
	}
}