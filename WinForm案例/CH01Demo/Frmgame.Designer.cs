namespace CH01Demo
{
    partial class Frmgame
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frmgame));
            this.picUser1 = new System.Windows.Forms.PictureBox();
            this.picUser2 = new System.Windows.Forms.PictureBox();
            this.picUser3 = new System.Windows.Forms.PictureBox();
            this.picComputer = new System.Windows.Forms.PictureBox();
            this.userScore = new System.Windows.Forms.Label();
            this.computerScore = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.picUser1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picUser2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picUser3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picComputer)).BeginInit();
            this.SuspendLayout();
            // 
            // picUser1
            // 
            this.picUser1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picUser1.BackgroundImage")));
            this.picUser1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picUser1.Location = new System.Drawing.Point(53, 26);
            this.picUser1.Name = "picUser1";
            this.picUser1.Size = new System.Drawing.Size(91, 127);
            this.picUser1.TabIndex = 0;
            this.picUser1.TabStop = false;
            this.picUser1.Click += new System.EventHandler(this.picUser1_Click);
            // 
            // picUser2
            // 
            this.picUser2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picUser2.BackgroundImage")));
            this.picUser2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picUser2.Location = new System.Drawing.Point(53, 159);
            this.picUser2.Name = "picUser2";
            this.picUser2.Size = new System.Drawing.Size(91, 127);
            this.picUser2.TabIndex = 1;
            this.picUser2.TabStop = false;
            this.picUser2.Click += new System.EventHandler(this.picUser2_Click);
            // 
            // picUser3
            // 
            this.picUser3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picUser3.BackgroundImage")));
            this.picUser3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picUser3.Location = new System.Drawing.Point(53, 292);
            this.picUser3.Name = "picUser3";
            this.picUser3.Size = new System.Drawing.Size(91, 127);
            this.picUser3.TabIndex = 2;
            this.picUser3.TabStop = false;
            this.picUser3.Click += new System.EventHandler(this.picUser3_Click);
            // 
            // picComputer
            // 
            this.picComputer.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picComputer.BackgroundImage")));
            this.picComputer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picComputer.Location = new System.Drawing.Point(643, 159);
            this.picComputer.Name = "picComputer";
            this.picComputer.Size = new System.Drawing.Size(134, 139);
            this.picComputer.TabIndex = 3;
            this.picComputer.TabStop = false;
            this.picComputer.Click += new System.EventHandler(this.picComputer_Click);
            // 
            // userScore
            // 
            this.userScore.AutoSize = true;
            this.userScore.Font = new System.Drawing.Font("宋体", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.userScore.Location = new System.Drawing.Point(274, 66);
            this.userScore.Name = "userScore";
            this.userScore.Size = new System.Drawing.Size(36, 37);
            this.userScore.TabIndex = 4;
            this.userScore.Text = "0";
            this.userScore.Click += new System.EventHandler(this.label1_Click);
            // 
            // computerScore
            // 
            this.computerScore.AutoSize = true;
            this.computerScore.Font = new System.Drawing.Font("宋体", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.computerScore.Location = new System.Drawing.Point(522, 66);
            this.computerScore.Name = "computerScore";
            this.computerScore.Size = new System.Drawing.Size(36, 37);
            this.computerScore.TabIndex = 5;
            this.computerScore.Text = "0";
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("隶书", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox1.Location = new System.Drawing.Point(208, 12);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(168, 50);
            this.textBox1.TabIndex = 6;
            this.textBox1.Text = "你的得分";
            // 
            // textBox2
            // 
            this.textBox2.Font = new System.Drawing.Font("隶书", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox2.Location = new System.Drawing.Point(469, 13);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(159, 50);
            this.textBox2.TabIndex = 7;
            this.textBox2.Text = "烏薩奇分";
            // 
            // Frmgame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.computerScore);
            this.Controls.Add(this.userScore);
            this.Controls.Add(this.picComputer);
            this.Controls.Add(this.picUser3);
            this.Controls.Add(this.picUser2);
            this.Controls.Add(this.picUser1);
            this.Name = "Frmgame";
            this.Text = "Frmgame";
            ((System.ComponentModel.ISupportInitialize)(this.picUser1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picUser2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picUser3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picComputer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picUser1;
        private System.Windows.Forms.PictureBox picUser2;
        private System.Windows.Forms.PictureBox picUser3;
        private System.Windows.Forms.PictureBox picComputer;
        private System.Windows.Forms.Label userScore;
        private System.Windows.Forms.Label computerScore;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
    }
}