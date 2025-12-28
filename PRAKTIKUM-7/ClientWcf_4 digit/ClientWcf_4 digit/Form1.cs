using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClientWcf_A065
{
    public partial class Form1: Form
    {

        ClientWcf_4_digit.wcfService.CalculatorClient myService;
        double hasil;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            myService = new ClientWcf_4_digit.wcfService.CalculatorClient();

        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            hasil = myService.tambah(int.Parse(txtA.Text), int.Parse(txtB.Text));
            txtHasil.Text = hasil.ToString();

        }

        private void btnKurang_Click(object sender, EventArgs e)
        {
            hasil = myService.kurang(int.Parse(txtA.Text), int.Parse(txtB.Text));
            txtHasil.Text = hasil.ToString();
        }

        private void btnBagi_Click(object sender, EventArgs e)
        {
            hasil = myService.bagi(int.Parse(txtA.Text), int.Parse(txtB.Text));
            txtHasil.Text = hasil.ToString();
        }

        private void btnKali_Click(object sender, EventArgs e)
        {
            hasil = myService.kali(int.Parse(txtA.Text), int.Parse(txtB.Text));
            txtHasil.Text = hasil.ToString();
        }
    }
}
