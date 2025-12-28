using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASPNET_23SA31A065
{
	public partial class Tugas : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{

		}
        protected void btnSimpan_Click(object sender, EventArgs e)
        {
            // Ambil path dari input TextBox
            string path = txtPath.Text;

            // Validasi agar path tidak kosong
            if (string.IsNullOrWhiteSpace(path))
            {
                lblStatus.ForeColor = System.Drawing.Color.Red;
                lblStatus.Text = "Path penyimpanan file harus diisi!";
                return;
            }

            // Ambil data dari input TextBox
            string nama = txtNama.Text;
            string nim = txtNim.Text;
            string matkul = txtMatkul.Text;
            string nilai = txtNilai.Text;

            // Validasi sederhana agar input data mahasiswa tidak kosong
            if (string.IsNullOrWhiteSpace(nama) || string.IsNullOrWhiteSpace(nim) || string.IsNullOrWhiteSpace(matkul) || string.IsNullOrWhiteSpace(nilai))
            {
                lblStatus.ForeColor = System.Drawing.Color.Red;
                lblStatus.Text = "Semua field data mahasiswa harus diisi!";
                return;
            }

            // Siapkan data yang akan ditulis ke file dalam bentuk array
            string[] dataMahasiswa = {
                "------------------------------------",
                $"Nama Mahasiswa : {nama}",
                $"NIM            : {nim}",
                $"Mata Kuliah    : {matkul}",
                $"Nilai          : {nilai}"
            };

            // Cek apakah file sudah ada atau belum
            if (!File.Exists(path))
            {
                // Jika file BELUM ADA, buat file baru dan tulis datanya menggunakan WriteAllLines
                File.WriteAllLines(path, dataMahasiswa);
                lblStatus.ForeColor = System.Drawing.Color.Green;
                lblStatus.Text = "File berhasil dibuat dan data pertama disimpan!";
            }
            else
            {
                // Jika file SUDAH ADA, tambahkan data baru ke file tersebut menggunakan AppendAllText
                // Tambahkan NewLine agar ada spasi antar data
                string dataUntukAppend = Environment.NewLine + string.Join(Environment.NewLine, dataMahasiswa);
                File.AppendAllText(path, dataUntukAppend);
                lblStatus.ForeColor = System.Drawing.Color.Blue;
                lblStatus.Text = "Data baru berhasil ditambahkan!";
            }

            // Kosongkan TextBox setelah data disimpan
            txtNama.Text = string.Empty;
            txtNim.Text = string.Empty;
            txtMatkul.Text = string.Empty;
            txtNilai.Text = string.Empty;
        }

        protected void btnRead_Click(object sender, EventArgs e)
        {
            if (fileupload1.HasFile)
            {
                using (StreamReader reader = new StreamReader(fileupload1.PostedFile.InputStream))
                {
                    textBoxContents.Text = reader.ReadToEnd();
                }
            }
            else
            {
                textBoxContents.Text = "Silahkan pilih file yang ingin dibaca terlebih dahulu!";
            }
        }

    }
}