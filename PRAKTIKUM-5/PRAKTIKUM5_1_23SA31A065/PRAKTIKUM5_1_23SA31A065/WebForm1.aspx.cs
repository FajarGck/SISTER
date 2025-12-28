using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PRAKTIKUM5_1_23SA31A065
{
	public partial class WebForm1 : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{

		}
		// NIM: 23SA31A065
        protected void Button1_Click(object sender, EventArgs e)
        {
			DataSet ds = new DataSet();
			ds.ReadXml(Server.MapPath("~/XMLFile1.xml"));
			GridView1.DataSource = ds.Tables[0];
			GridView1.DataBind();
        }
    }
}