using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASPNET_23SA31A065
{
	public partial class index : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{

		}

		protected void btnCreate_Click(object sender, EventArgs e)
		{
			string path = txtpath.Text;
			if (!File.Exists(path)) {
				string[] buatText = { "Hello", "Selamat Datang di Praktikum SISTER" };
				File.WriteAllLines(path, buatText);

			}

			string appendText = "ini adalah Text" + Environment.NewLine;
			File.AppendAllText(path, appendText);
			lblTxt.Text = "File Berhasil Dibuat";
		}

        protected void btnRead_Click(object sender, EventArgs e)
        {
            if (fileUpload1.HasFile)
            {
                using (StreamReader reader = new StreamReader(fileUpload1.PostedFile.InputStream))
                {
                    TextBoxContents.Text = reader.ReadToEnd();
                }
            }
            else
            {
                TextBoxContents.Text = "Silahkan pilih / unggah file dulu";
            }
        }
    }
}