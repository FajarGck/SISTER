namespace P4_23SA31A065_FAJAR_RAMADHAN_GAME
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.player1 = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.player2 = new System.Windows.Forms.Button();
            this.player3 = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblPly1 = new System.Windows.Forms.Label();
            this.lblPly2 = new System.Windows.Forms.Label();
            this.lblPly3 = new System.Windows.Forms.Label();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // player1
            // 
            this.player1.BackColor = System.Drawing.Color.Transparent;
            this.player1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("player1.BackgroundImage")));
            this.player1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.player1.Location = new System.Drawing.Point(41, 27);
            this.player1.Name = "player1";
            this.player1.Size = new System.Drawing.Size(114, 81);
            this.player1.TabIndex = 0;
            this.player1.UseVisualStyleBackColor = false;
            this.player1.Click += new System.EventHandler(this.player1_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblPly3);
            this.panel1.Controls.Add(this.lblPly2);
            this.panel1.Controls.Add(this.lblPly1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.btnStart);
            this.panel1.Location = new System.Drawing.Point(0, 347);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(940, 100);
            this.panel1.TabIndex = 4;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // player2
            // 
            this.player2.BackColor = System.Drawing.Color.Transparent;
            this.player2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("player2.BackgroundImage")));
            this.player2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.player2.Location = new System.Drawing.Point(41, 124);
            this.player2.Name = "player2";
            this.player2.Size = new System.Drawing.Size(114, 111);
            this.player2.TabIndex = 5;
            this.player2.UseVisualStyleBackColor = false;
            // 
            // player3
            // 
            this.player3.BackColor = System.Drawing.Color.Transparent;
            this.player3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("player3.BackgroundImage")));
            this.player3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.player3.Location = new System.Drawing.Point(41, 260);
            this.player3.Name = "player3";
            this.player3.Size = new System.Drawing.Size(114, 81);
            this.player3.TabIndex = 6;
            this.player3.UseVisualStyleBackColor = false;
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.Transparent;
            this.btnStart.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnStart.BackgroundImage")));
            this.btnStart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnStart.Location = new System.Drawing.Point(41, 16);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(114, 84);
            this.btnStart.TabIndex = 7;
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click_1);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(188, 50);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(59, 16);
            this.label7.TabIndex = 8;
            this.label7.Text = "Player 1:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(357, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 16);
            this.label1.TabIndex = 9;
            this.label1.Text = "Player 2:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(581, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 16);
            this.label2.TabIndex = 10;
            this.label2.Text = "Player 3:";
            // 
            // lblPly1
            // 
            this.lblPly1.AutoSize = true;
            this.lblPly1.Location = new System.Drawing.Point(253, 50);
            this.lblPly1.Name = "lblPly1";
            this.lblPly1.Size = new System.Drawing.Size(14, 16);
            this.lblPly1.TabIndex = 11;
            this.lblPly1.Text = "0";
            // 
            // lblPly2
            // 
            this.lblPly2.AutoSize = true;
            this.lblPly2.Location = new System.Drawing.Point(422, 50);
            this.lblPly2.Name = "lblPly2";
            this.lblPly2.Size = new System.Drawing.Size(14, 16);
            this.lblPly2.TabIndex = 12;
            this.lblPly2.Text = "0";
            // 
            // lblPly3
            // 
            this.lblPly3.AutoSize = true;
            this.lblPly3.Location = new System.Drawing.Point(646, 50);
            this.lblPly3.Name = "lblPly3";
            this.lblPly3.Size = new System.Drawing.Size(14, 16);
            this.lblPly3.TabIndex = 13;
            this.lblPly3.Text = "0";
            // 
            // timer2
            // 
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(938, 450);
            this.Controls.Add(this.player3);
            this.Controls.Add(this.player2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.player1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button player1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button player2;
        private System.Windows.Forms.Button player3;
        private System.Windows.Forms.Label lblPly1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblPly3;
        private System.Windows.Forms.Label lblPly2;
        private System.Windows.Forms.Timer timer2;
    }
}

