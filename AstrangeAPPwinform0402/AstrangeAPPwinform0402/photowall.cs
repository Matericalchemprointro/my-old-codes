using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AstrangeAPPwinform0402
{
    public partial class photowall : Form
    {
        public photowall()
        {
            InitializeComponent();
        }
        int index = 0;//定义一个全局变量来记录当前图片的索引
        private void button2_Click(object sender, EventArgs e)
        {
            this.timer1.Enabled = true ;//通过取反的方式来实现定时器的启用和禁用
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.pictureBox1.Image = Image.FromFile(string.Format("img/{0}.jpg",index));//通过点击图片框来切换图片
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.index--;//每次点击按钮时，索引減1
            if (index<0)
            {
                index = 89;
            }
            this.pictureBox1.Image = Image.FromFile(string.Format("img/{0}.jpg", index));//通过点击按钮来切换图片
            this.Text = "圖片" + index;//通过设置窗体的Text属性来显示当前图片的索引
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.index++;//每次点击按钮时，索引加1
            if (index >= 89)
            {
                index = 0;
            }
            this.pictureBox1.Image = Image.FromFile(string.Format("img/{0}.jpg", index));//通过点击按钮来切换图片
            this.Text = "圖片" + index;//通过设置窗体的Text属性来显示当前图片的索引
        }

        private void photowall_Load(object sender, EventArgs e)
        {
            this.pictureBox1.Image = Image.FromFile(string.Format("img/{0}.jpg", index));//在窗体加载时显示第一张图片
            this.Text = "圖片" + index;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //int sj = 1;//定义一个变量来记录时间间隔
            this.index++;//每次点击按钮时，索引加1
            if (index >= 89)
            {
                index = 0;
            }
            this.pictureBox1.Image = Image.FromFile(string.Format("img/{0}.jpg", index));//通过点击按钮来切换图片
            this.Text = "圖片" + index;//通过设置窗体的Text属性来显示当前图片的索引
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
        this.timer1.Enabled = false;//通过取反的方式来实现定时器的启用和禁用
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (this.pictureBox1.Image != null) ;
        }
    }
}
