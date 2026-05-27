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
    public partial class hw1 : Form
    {
        int[,] arr = new int[3, 5] { { 1, 2, 3, 4, 5 }, { 4, 5, 6, 7, 8 }, { 4, 5, 6, 7, 8 } };
        public hw1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {


            this.textBox1.Text = arr[0, 0].ToString() + " " + arr[0, 1].ToString() + " " + arr[0, 2].ToString() + " " + arr[0, 3].ToString() + " " + arr[0, 4].ToString() + "\r\n" +
    arr[1, 0].ToString() + " " + arr[1, 1].ToString() + " " + arr[1, 2].ToString() + " " + arr[1, 3].ToString() + " " + arr[1, 4].ToString() + "\r\n" +
    arr[2, 0].ToString() + " " + arr[2, 1].ToString() + " " + arr[2, 2].ToString() + " " + arr[2, 3].ToString() + " " + arr[2, 4].ToString();
            ;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int hgCount = 0;

            for (int i = 0; i < 3; i++)
            {
                // 内层遍历列数
                for (int j = 0; j < 5; j++)
                {
                   
                    MessageBox.Show($" 第{i+1} 個班,第{j+1}個學生,成績是{arr[i,j]}" );
                    //
                }

            }

            





        }

        private void button3_Click(object sender, EventArgs e)
        {

            string[,] names = new string[3, 10] {
                { "aaaa", "bbbb", "cccc", "dddd", "eeee", "ffff", "gggg", "qqqq", "wwww", "oooo" },
                { "建材", "機電", "團播", "微商", "通廁", "化肥", "保險", "沐足", "男模", "洪興"  },
                {  "王總", "張姐", "週總", "唐總", "王姐", "Lisa", "老登", "七七", "龍哥", "揸fit" }
            };
            int n1 = names.GetLength(0);// 获取行数
            int n2 = names.GetLength(1);// 获取列数
            MessageBox.Show($"行数: {n1}, 列数: {n2}");// 输出行数和列数

            int col = int.Parse(textBox2.Text);// 获取用户输入的列数
            int row = int.Parse(textBox2.Text);// 获取用户输入的行数



            /*  string[] name1 = { "aaaa", "bbbb", "cccc", "dddd", "eeee", "ffff", "gggg", "qqqq", "wwww", "oooo" };
                 string[] name2 = { "建材", "機電", "團播", "微商", "通廁", "化肥", "保險", "管家", "碼農", "洪興" };
                 string[] name3 = { "王總", "張姐", "週總", "唐總", "王姐", "Lisa", "老登", "烏薩奇", "龍哥", "揸fit" };*/

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        /*private void button1_Click(object sender, EventArgs e)
{
// 1. 定义并初始化二维数组
int[,] arr = new int[3, 5] {
{1, 2, 3, 4, 5},
{4, 5, 6, 7, 8},
{4, 5, 6, 7, 8}
};

// 2. 准备一个空字符串，用来存放结果
string result = "";

// 3. 使用双重循环遍历数组
// 外层循环控制“行” (0 到 2)
for (int i = 0; i < 3; i++)
{
// 内层循环控制“列” (0 到 4)
for (int j = 0; j < 5; j++)
{
// 把当前的数字取出来，加上空格，拼接到结果里
result += arr[i, j] + " ";
}
// 每一行输出完后，加一个换行符，让文本框里的格式好看点
result += "\r\n";
}

// 4. 最后一次性把拼好的字符串显示在文本框里
this.textBox1.Text = result;
}*/



    }
    }
