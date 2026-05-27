using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CH01Demo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random random=new Random();

            random.Next();
            if (this.BackColor == Color.Red)
                this.BackColor = Color.Green;
            else if (this.BackColor == Color.Green)
                this.BackColor = Color.Blue;
            else if (this.BackColor == Color.Blue)
                this.BackColor = Color.Red;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Width += 50;
            this.Height += 30;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Width -= 50;
            this.Height -= 30;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Top -= 50;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Left -= 50;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Top += 50;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Left += 50;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            
            Form2 f = new Form2();
            f.Show();
            //可以隱藏也可以關閉
            //this.Hide();
            //this.Close();

        }

        private void button9_Click(object sender, EventArgs e)
        {
            calc f = new calc();
            f.Show();
        }

        private void btndel_Click(object sender, EventArgs e)
        {
            //参数详解：提示信息，标题，按钮，图标
            MessageBox.Show("你确定要删除吗?","提示",MessageBoxButtons. YesNoCancel, MessageBoxIcon.Warning);
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            // 关闭整个应用程序
            Application.Exit();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Frmgame f = new Frmgame();
            f.Show();
            this.Hide();
        }
    }
}
