using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hw0407
{
    public partial class frmVoice : Form
    {
        public frmVoice()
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
            else if (selectedStudent == "赵六") // 如果选中的学生是赵六
            {
                SystemSounds.Hand.Play(); // 播放系统默认的错误音
            }
        }
    }
}
