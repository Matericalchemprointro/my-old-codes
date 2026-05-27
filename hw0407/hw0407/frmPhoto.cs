using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hw0407
{
    public partial class frmPhoto : Form
    {
        public frmPhoto()
        {
            InitializeComponent();
        }
        int index = 0;
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.pictureBox1.Image = Image.FromFile(string.Format("img/{0}.jpg", index));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.index--;//每次点击按钮时，索引減1
            if (index < 0)
            {
                index = 89;
            }
            this.pictureBox1.Image = Image.FromFile(string.Format("img/{0}.jpg", index));//通过点击按钮来切换图片
            this.Text = "圖片" + index;
        }

        private void button2_Click(object sender, EventArgs e)
        {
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
            this.timer1.Enabled = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.timer1.Enabled = false;
        }
    }
}
