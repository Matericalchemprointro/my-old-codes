using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media; // 用于播放声音
using System.Threading; // 用于线程休眠

/// <summary>
/// 隨機點名的功能，從學生名單中隨機選擇一個學生，並根據選中的學生播放不同的提示音

namespace AstrangeAPPwinform0402
{
    public partial class dianming : Form
    {
        public dianming()
        {
            InitializeComponent();
        }

        Random rd = new Random();

        private void button1_Click(object sender, EventArgs e)
        {
            // 定义一个字符串数组来存储学生的名字
            string[] students = { "张三", "李四", "王五", "赵六", "钱七", "孙八", "周九", "吴十" };
            // 使用随机数生成器来随机选择一个学生的名字
            int index = rd.Next(students.Length); // 生成一个0到students.Length-1之间的随机数
            // 获取随机选择的学生名字
            string selectedStudent = students[index];
            Console.WriteLine("開始點名");// 在控制台输出开始点名的提示
            Thread.Sleep(1000); // 暂停1秒钟，模拟点名过程
            Console.WriteLine($"選中的人是「{selectedStudent}」");
            if (selectedStudent == "张三") // 如果选中的学生是张三
            {
                SystemSounds.Beep.Play(); // 播放系统默认的提示音
            }
            else if (selectedStudent == "李四") // 如果选中的学生是李四
            {
                SystemSounds.Exclamation.Play(); // 播放系统默认的警告音
            }
            else if (selectedStudent == "王五") // 如果选中的学生是王五
            {
                SystemSounds.Asterisk.Play(); // 播放系统默认的提示音
            }





            }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            this.Text=textBox1.Text;
        }
    }
}
