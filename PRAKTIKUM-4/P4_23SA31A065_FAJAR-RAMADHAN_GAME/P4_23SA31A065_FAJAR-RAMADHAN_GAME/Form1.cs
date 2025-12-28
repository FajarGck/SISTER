using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P4_23SA31A065_FAJAR_RAMADHAN_GAME
{
    public partial class Form1 : Form

    {
        // NIM: 23SA31A065
        public bool PlayAgain = false;
        static Random r;
        static Thread player1thd;
        static Thread player2thd;
        static Thread player3thd;
        public static int countPlyr1;
        public static int countPlyr2;
        public static int countPlyr3;
        public Form1()
        {
            InitializeComponent();
            countPlyr1 = 0;
            countPlyr2 = 0;
            countPlyr3 = 0;
            r = new Random();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // NIM : 23SA31A065
        public static void Player1()
        {
            while (true)
            {
                Thread.Sleep(50);
                if (countPlyr1 > 650)
                {
                    player1thd.Abort();
                    break;
                }
                countPlyr1 = countPlyr1 + (1 + r.Next(6));
            }
        }
        public static void Player2()
        {
            while (true)
            {
                Thread.Sleep(50);
                if (countPlyr2 > 650)
                {
                    player2thd.Abort();
                    break;
                }
                countPlyr2 = countPlyr2 + (1 + r.Next(6));
            }
        }
        public static void Player3()
        {
            while (true)
            {
                Thread.Sleep(50);
                if (countPlyr3 > 650)
                {
                    player3thd.Abort();
                    break;
                }
                countPlyr3 = countPlyr3 + (1 + r.Next(6));
            }
        }

      

        // NIM 23SA31A065
        private void timer2_Tick_1(object sender, EventArgs e)
        {
            bool check = false;

            if (countPlyr1 > 650)
            {
                timer2.Stop();
                countPlyr1 = 0;
                countPlyr2 = 0;
                countPlyr3 = 0;
                check = true;
                int i = Int32.Parse(lblPly1.Text);
                i++;
                lblPly1.Text = i.ToString();
                MessageBox.Show("Player 1 Win The Race!!");
            }
            else if (countPlyr2 > 650)
            {
                timer2.Stop();
                countPlyr1 = 0;
                countPlyr2 = 0;
                countPlyr3 = 0;
                check = true;
                int i = Int32.Parse(lblPly2.Text);
                i++;
                lblPly2.Text = i.ToString();
                MessageBox.Show("Player 2 Win The Race!!");
            }
            else if (countPlyr3 > 650)
            {
                timer2.Stop();
                countPlyr1 = 0;
                countPlyr2 = 0;
                countPlyr3 = 0;
                check = true;
                int i = Int32.Parse(lblPly3.Text);
                i++;
                lblPly3.Text = i.ToString();
                MessageBox.Show("Player 3 Win The Race!!");
            }
            else if (check == false)
            {
                player1.Left = countPlyr1;
                player2.Left = countPlyr2;
                player3.Left = countPlyr3;
            }
        }

        // NIM: 23SA31A065
        private void btnStart_Click_1(object sender, EventArgs e)
        {
            countPlyr1 = 0;
            countPlyr2 = 0;
            countPlyr3 = 0;

            player1thd = new Thread(new ThreadStart(Player1));
            player1thd.IsBackground = true;
            player1thd.Start();

            player2thd = new Thread(new ThreadStart(Player2));
            player2thd.IsBackground = true;
            player2thd.Start();

            player3thd = new Thread(new ThreadStart(Player3));
            player3thd.IsBackground = true;
            player3thd.Start();

            timer2.Start();
        }

        private void player1_Click(object sender, EventArgs e)
        {

        }
    }
}
