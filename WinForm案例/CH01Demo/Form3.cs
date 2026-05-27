using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Button = System.Windows.Forms.Button;

namespace CH01Demo
{
    public partial class calc : Form
    {
        public string typy { get; private set; }

        double num1, num2, result;
        string type;

        private void btnjia_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            this.typy = btn.Text;
            this.num1= double.Parse(this.txtResult.Text);
            this.lbNum1.Text = this.num1.ToString();
            //清空結果框
            this.txtResult.Text = " ";
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void btndeng_Click(object sender, EventArgs e)
        {
            //確定第二個操作數
            this.num2 = double.Parse(this.txtResult.Text);
            this.lbNum2.Text = this.num2.ToString();

            //計算
            if (this.typy == "+")
                this.result = this.num1 + this.num2;
            else if (this.typy == "-")
                this.result = this.num1 - this.num2;
            else if (this.typy == "*")
                this.result = this.num1 * this.num2;
            else if (this.typy == "/")
                this.result = this.num1 / this.num2;

            //顯示結果
            //老師的版本是如下註釋
            //this txtResult.Test = this.result+" ";
            this.txtResult.Text = this.result.ToString();






        }

        private void lbNum1_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {

            txtResult.Text = "0";




            //如果文本框中有内容長度大於0
            //if (txtResult.Text.Length > 0)
            //{
            //    // 如果文本框中有内容長度大於1
            //    if (txtResult.Text.Length > 1)
            //    {
            //        // 
            //        txtResult.Text = txtResult.Text.Substring(0, txtResult.Text.Length - 1);
            //    }
            //    else
            //    {
            //        //
            //        txtResult.Text = "0";
            //    }
            //}















        }

        private void button1_Click(object sender, EventArgs e)
        {
            //文本長度減一
            ///老師的版本
            ///先要獲取數字框中的數字
            ///string num = this.txtResult.Text;
            ///為空檢測
            ///if (num =="")return;
            ///裁剪Substring(0, 长度-1) 的意思是：从第0位开始，保留到倒数第二位
            ///num = num.Substring(0, num.Length - 1);
            ///刷新顯示
            ///this.txtResult.Text = num;


            txtResult.Text = txtResult.Text.Remove(txtResult.Text.Length - 1);
        }

        private void calc_FormClosed(object sender, FormClosedEventArgs e)
        {
            //参数详解：提示信息，标题，按钮，图标
            MessageBox.Show("你确定要離開吗?","提示",MessageBoxButtons. YesNoCancel, MessageBoxIcon.Warning);
        }

        public calc()
        {
            InitializeComponent();
        }

        private void btnNum1_Click(object sender, EventArgs e)
        {
            ///<summary>
            ///計算類型的按鈕事件




            //觸發事件的按鈕
            System.Windows.Forms.Button btn =(Button)sender;
            //获取按钮的文本
            string num = btn.Text;
            //將數字追加到結果框
             this.txtResult.Text += num;

        }
    }
}
