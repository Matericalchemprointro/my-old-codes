using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MovieTickerSystem
{
    public partial class Form1 : Form
    { // 1. 声明容器 (用来自动排列按钮)
        private FlowLayoutPanel flowPanel;


        // 2. 声明显示信息的标签
        private Label infoLabel;

        public Form1()
        {
            // 构造函数：程序启动时先调用初始化
            InitializeMyCustomUI();
            InitializeComponent();
        }

        private void InitializeMyCustomUI()
        {
            // ============================
            // 第一部分：设置窗体本身 (画布)
            // ============================
            this.Text = "纯代码影院选座";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(230, 230, 230); // 高级灰背景

            // ============================
            // 第二部分：实例化容器 (FlowLayoutPanel)
            // ============================
            flowPanel = new FlowLayoutPanel();

            // 设置容器的属性
            flowPanel.Location = new Point(50, 30);       // 距离左上角的位置
            flowPanel.Size = new Size(680, 400);         // 容器的大小
            flowPanel.BackColor = Color.White;           // 容器背景白色
            flowPanel.BorderStyle = BorderStyle.FixedSingle; // 加个边框
            flowPanel.AutoScroll = true;                 // 内容太多时自动出现滚动条
            flowPanel.Padding = new Padding(10);         // 内部留白，防止按钮贴边
           
            flowPanel.Padding = new Padding(10);

            // 设置容器内每个子控件（按钮）之间的间距
            // 注意：Margin 是设置在按钮上的，不是 flowPanel 上
            // 我们会在创建按钮时设置 btn.Margin = new Padding(5);



            //flowPanel.Gap = 10;                          // 按钮之间的间距 (注意：Gap属性在较新版本才有，如果没有可以用Margin代替)

            // 关键：把容器添加到窗体上！
            this.Controls.Add(flowPanel);

            // ============================
            // 第三部分：实例化信息标签
            // ============================
            infoLabel = new Label();
            infoLabel.Text = "请点击下方的座位按钮";
            infoLabel.Location = new Point(50, 450);
            infoLabel.Size = new Size(400, 30);
            infoLabel.Font = new Font("微软雅黑", 12F, FontStyle.Bold);
            infoLabel.ForeColor = Color.DodgerBlue;

            // 关键：把标签也添加到窗体上！
            this.Controls.Add(infoLabel);

            // ============================
            // 第四部分：循环生成“高级”按钮
            // ============================
            for (int i = 1; i <= 30; i++)
            {
                Button btn = new Button();
                btn.Text = i + "号座位";
                btn.Size = new Size(100, 40);

                // 【美感关键】设置按钮样式
                btn.FlatStyle = FlatStyle.Flat;            // 扁平化风格
                btn.BackColor = Color.White;               // 默认白底
                btn.FlatAppearance.BorderColor = Color.Silver; // 边框银色
                btn.FlatAppearance.BorderSize = 1;         // 边框宽度
                btn.Cursor = Cursors.Hand;                 // 鼠标放上去变小手

                // 【交互关键】给按钮绑定点击事件
                // 这里用 Lambda 表达式，让每个按钮都知道自己是谁
                btn.Click += (sender, e) =>
                {
                    Button clickedBtn = sender as Button;
                    infoLabel.Text = "你选择了：" + clickedBtn.Text;
                    clickedBtn.BackColor = Color.OrangeRed; // 点了变红
                };

                // 【鼠标悬停效果】
                btn.MouseEnter += (sender, e) =>
                {
                    Button b = sender as Button;
                    if (b.BackColor != Color.OrangeRed) // 如果没被选中
                    {
                        b.BackColor = Color.LightCyan;    // 悬停变青色
                    }
                };

                btn.MouseLeave += (sender, e) =>
                {
                    Button b = sender as Button;
                    if (b.BackColor != Color.OrangeRed) // 如果没被选中
                    {
                        b.BackColor = Color.White;      // 离开变回白色
                    }
                };

                // 关键：把按钮添加到“容器”里，而不是直接添加到窗体
                flowPanel.Controls.Add(btn);
            }
            // 关键：把容器和标签添加到窗体上，它们才会显示出来
            this.Controls.Add(flowPanel);
            this.Controls.Add(infoLabel);
        }


       
    }
}
