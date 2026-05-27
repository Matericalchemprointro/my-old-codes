using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace numberbutton0407
{
    public partial class Form1 : Form
    {
        //在窗体类中实例化一个按钮对象？？不是 是在具体的事件中实例化一个按钮对象

        //坐标为按钮的初始位置
        int x = 25, y = 35;

        int btnIndex = 0;//按钮索引

        //随机数
        Random rnd = new Random();
        /// <summary>
        /// 生成按钮的点击事件
        /// </summary>
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //定义一个按钮索引
            Button btn = new Button ();
            //2.初始化按钮
            btn.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            btn.Location = new System.Drawing.Point(x, y);
            btn.Name = "btnNum"+btnIndex++;
            btn.Size = new System.Drawing.Size(90, 45);
            btn.TabIndex = 0;
            btn.Text = "15"; //string.Format(" {0} \r\nX: {1},Y: {2}",rnd. Next(1, 101).ToString()，x， y);
            btn.UseVisualStyleBackColor = true;
            //btn.Click += new System.EventHandler(this.btn_Click);
            //将按钮添加到窗体上
            this.groupBox1.Controls.Add(btn);  
            //更新坐标
            x += 100;
            if (x > 500)
            {
                x = 25;
                y += 50;
            }
        }
    }
}
