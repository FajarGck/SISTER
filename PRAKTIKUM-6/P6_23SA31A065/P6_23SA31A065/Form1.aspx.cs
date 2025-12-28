using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace P6_23SA31A065
{
	public partial class Form1 : System.Web.UI.Page
	{
        Aritmathic obj = new Aritmathic();
        int a, b, c;
        protected void btnSub_Click(object sender, EventArgs e)
        {
            a = Convert.ToInt32(txtFno.Text);
            b = Convert.ToInt32(txtSno.Text);
            c = obj.Sub(a, b);
            lblResult.Text = c.ToString();
        }

        protected void btnMul_Click(object sender, EventArgs e)
        {
            a = Convert.ToInt32(txtFno.Text);
            b = Convert.ToInt32(txtSno.Text);
            c = obj.Mul(a, b);
            lblResult.Text = c.ToString();
        }

        protected void btnDiv_Click(object sender, EventArgs e)
        {
            a = Convert.ToInt32(txtFno.Text);
            b = Convert.ToInt32(txtSno.Text);
            c = obj.Div(a, b);
            lblResult.Text = c.ToString();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            a = Convert.ToInt32(txtFno.Text);
            b = Convert.ToInt32(txtSno.Text);
            c = obj.Add(a, b);
            lblResult.Text = c.ToString();
        }

        protected void Page_Load(object sender, EventArgs e)
		{

		}
	}
}