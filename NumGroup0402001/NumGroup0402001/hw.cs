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
    public partial class hw : Form
    {
        public hw()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("点名开始！");
            string[] names = { "橘子", "汽水", "菜菜", "小八", "乌萨", "周八", "老九", "郑十", "陈十一", "褚十二" };
            Color[] colors = { Color.Red, Color.Orange, Color.Yellow, Color.Green, Color.Blue, Color.Indigo, Color.Violet, Color.Purple, Color.Brown, Color.Gray };
            Random rand = new Random();
            int index = rand.Next(0, names.Length); // 生成 0 到 9 的随机数

            this.textBox1.Text = names[index]; // 显示点到的名字
            this.textBox1.BackColor = colors[index]; // 设置文本颜色为对应的颜色
            MessageBox.Show("点到的人是: " + names[index]);

            
        }
    }
}
