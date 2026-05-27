using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NumGroup0402001
{
    public partial class Form1 : Form
    {
        int[] arr15 = { 23, 85, 97, 76, 45 };
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            
            this.textBox1.Text = arr15[0].ToString() + " " + arr15[1].ToString() + " " + arr15[2].ToString() + " " + arr15[3].ToString() + " " + arr15[4].ToString();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int oldNumber = int.Parse(this.oldNum.Text);//將輸入的字串收集
            int newNumber = int.Parse(this.newNum.Text);//將需要改成什麼數字提前

            bool isFound = false;//先假設沒有發現，預設為false

            int index = -1;//紀錄找到的index，預設為-1，表示沒有找到
            for (int i = 0; i < arr15.Length; i++)
            {
                if (arr15[i] == oldNumber)
                {
                    index = i;//紀錄找到的index
                    isFound = true;
                    break;//找到就跳出迴圈
                }
            }
            //如果找到就改成新的數字，沒有找到就顯示沒有這個數字
            if (index !=-1)
            {
                this.arr15[index] = newNumber;
                MessageBox.Show("數字已經修改完成");
            }
            else
            {
                MessageBox.Show("沒有這個數字");
            }

            //顯示修改後的陣列
            this.textBox1.Text = " ";//先清空原本的內容
            this.textBox1.Text = arr15[0].ToString() + " " + arr15[1].ToString() + " " + arr15[2].ToString() + " " + arr15[3].ToString() + " " + arr15[4].ToString();





        }

        private void button3_Click(object sender, EventArgs e)
        {
            //顯示2d1的窗口
            hw1 f = new hw1();    
            f.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int delNumber = int.Parse(this.oldNum.Text);//將輸入的字串收集
            

            bool isFound = false;//先假設沒有發現，預設為false

            int index = -1;//紀錄找到的index，預設為-1，表示沒有找到
            for (int i = 0; i < arr15.Length; i++)
            {
                if (arr15[i] == delNumber)
                {
                    index = i;//紀錄找到的index
                    isFound = true;
                    break;//找到就跳出迴圈
                }
            }
            //如果找到就改成新的數字，沒有找到就顯示沒有這個數字
            if (index != -1)
            {
                this.arr15[index] = 0;
                MessageBox.Show("數字已經刪除");
            }
            else
            {
                MessageBox.Show("沒有這個數字");
            }

            //顯示修改後的陣列
            this.textBox1.Text = " ";//先清空原本的內容
            this.textBox1.Text = arr15[0].ToString() + " " + arr15[1].ToString() + " " + arr15[2].ToString() + " " + arr15[3].ToString() + " " + arr15[4].ToString();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            hw f = new hw();
            f.Show();
        }
    }
}
