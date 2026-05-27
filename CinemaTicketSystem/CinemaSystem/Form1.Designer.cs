using System.Drawing;
using System.Windows.Forms;

namespace CinemaSystem
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.tvSchedule = new System.Windows.Forms.TreeView();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbTicketType = new System.Windows.Forms.ComboBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblDirector = new System.Windows.Forms.Label();
            this.lblActor = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.lblStory = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tvSchedule
            // 
            this.tvSchedule.Font = new System.Drawing.Font("宋体", 15F);
            this.tvSchedule.Location = new System.Drawing.Point(12, 12);
            this.tvSchedule.Name = "tvSchedule";
            this.tvSchedule.Size = new System.Drawing.Size(223, 691);
            this.tvSchedule.TabIndex = 0;
            this.tvSchedule.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.tvSchedule_AfterSelect);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(53, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 26);
            this.label1.TabIndex = 1;
            this.label1.Text = "片名";
            // 
            // cmbTicketType
            // 
            this.cmbTicketType.FormattingEnabled = true;
            this.cmbTicketType.Location = new System.Drawing.Point(505, 180);
            this.cmbTicketType.Name = "cmbTicketType";
            this.cmbTicketType.Size = new System.Drawing.Size(192, 33);
            this.cmbTicketType.TabIndex = 3;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(420, 282);
            this.txtName.Multiline = true;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(267, 34);
            this.txtName.TabIndex = 4;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(113, 38);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(116, 26);
            this.lblName.TabIndex = 5;
            this.lblName.Text = "吉伊卡哇";
            // 
            // lblDirector
            // 
            this.lblDirector.AutoSize = true;
            this.lblDirector.Location = new System.Drawing.Point(177, 104);
            this.lblDirector.Name = "lblDirector";
            this.lblDirector.Size = new System.Drawing.Size(77, 26);
            this.lblDirector.TabIndex = 6;
            this.lblDirector.Text = "Jerry";
            // 
            // lblActor
            // 
            this.lblActor.AutoSize = true;
            this.lblActor.Location = new System.Drawing.Point(177, 183);
            this.lblActor.Name = "lblActor";
            this.lblActor.Size = new System.Drawing.Size(77, 26);
            this.lblActor.TabIndex = 7;
            this.lblActor.Text = "Jerry";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(186, 267);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(90, 26);
            this.lblType.TabIndex = 8;
            this.lblType.Text = "动画片";
            // 
            // lblStory
            // 
            this.lblStory.AutoSize = true;
            this.lblStory.Location = new System.Drawing.Point(503, 38);
            this.lblStory.Name = "lblStory";
            this.lblStory.Size = new System.Drawing.Size(64, 26);
            this.lblStory.TabIndex = 9;
            this.lblStory.Text = "剧情";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(503, 104);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(90, 26);
            this.lblPrice.TabIndex = 10;
            this.lblPrice.Text = "$28.00";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txtName);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.cmbTicketType);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.lblName);
            this.groupBox1.Controls.Add(this.lblDirector);
            this.groupBox1.Controls.Add(this.lblPrice);
            this.groupBox1.Controls.Add(this.lblActor);
            this.groupBox1.Controls.Add(this.lblType);
            this.groupBox1.Controls.Add(this.lblStory);
            this.groupBox1.Font = new System.Drawing.Font("宋体", 19F);
            this.groupBox1.Location = new System.Drawing.Point(241, 19);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(807, 322);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "电影详情";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(50, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 26);
            this.label2.TabIndex = 11;
            this.label2.Text = "导演";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(50, 183);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 26);
            this.label3.TabIndex = 12;
            this.label3.Text = "演员";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(35, 267);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(116, 26);
            this.label4.TabIndex = 13;
            this.label4.Text = "电影类型";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(404, 38);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 26);
            this.label5.TabIndex = 14;
            this.label5.Text = "故事";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(415, 104);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 26);
            this.label6.TabIndex = 15;
            this.label6.Text = "票价";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(335, 183);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(142, 26);
            this.label7.TabIndex = 16;
            this.label7.Text = "电影票类型";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(415, 241);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(272, 26);
            this.label8.TabIndex = 17;
            this.label8.Text = "请输入搜索的影片名称";
            // 
            // groupBox2
            // 
            this.groupBox2.Location = new System.Drawing.Point(253, 372);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(795, 374);
            this.groupBox2.TabIndex = 12;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "groupBox2";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1061, 809);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.tvSchedule);
            this.Name = "Form1";
            this.Text = "电影购票系统";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }


        // 贴在 InitializeComponent 方法的大括号 } 之后
        private void InitializeCustomControls()
        {
           /* // 设置窗体基本属性
            this.Text = "高级影院系统";
            this.StartPosition = FormStartPosition.CenterScreen; // 居中
            this.Size = new Size(1000, 600); // 宽一点
            this.BackColor = Color.FromArgb(240, 240, 240); // 这种灰白色比纯白护眼且高级
            this.Font = new Font("微软雅黑", 10F); // 全局字体
                                               // 假设你已经声明了 this.tvSchedule
            this.tvSchedule = new TreeView();

            // --- 高级美化开始 ---
            this.tvSchedule.Location = new Point(30, 30);
            this.tvSchedule.Size = new Size(250, 500);
            this.tvSchedule.BorderStyle = BorderStyle.None; // 去掉丑陋的黑框
            this.tvSchedule.BackColor = Color.White; // 白底
            this.tvSchedule.ForeColor = Color.DimGray; // 文字深灰
            this.tvSchedule.Font = new Font("微软雅黑", 11F, FontStyle.Bold);
            this.tvSchedule.LineColor = Color.Orange; // 连接线变橙色

            // 关键：让它支持绘制节点（如果你想做更复杂的颜色，需要开启 OwnerDraw，这里先用基础美化）
            this.tvSchedule.ItemHeight = 30; // 增加行高，显得不那么拥挤

            // 把它加到窗体上（这句最重要！）
            this.Controls.Add(this.tvSchedule);
            // 假设你已经声明了 this.flowLayoutPanel1
            this.flowLayoutPanel1 = new FlowLayoutPanel();

            // --- 高级美化开始 ---
            this.flowLayoutPanel1.Location = new Point(320, 30);
            this.flowLayoutPanel1.Size = new Size(620, 500);
            this.flowLayoutPanel1.BackColor = Color.White; // 白底卡片
            this.flowLayoutPanel1.BorderStyle = BorderStyle.FixedSingle; // 细边框
            this.flowLayoutPanel1.Padding = new Padding(20); // 内部留白
            this.flowLayoutPanel1.WrapContents = true; // 自动换行
            this.flowLayoutPanel1.AutoScroll = true; // 自动滚动条
            this.flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;

            // 给点阴影效果（WinForms 原生不支持阴影，我们用边框模拟层次感）
            this.flowLayoutPanel1.Margin = new Padding(10);

            // 把它加到窗体上
            this.Controls.Add(this.flowLayoutPanel1);
            // 模拟生成 20 个座位按钮，看看效果
            for (int i = 1; i <= 20; i++)
            {
                Button btn = new Button();
                btn.Text = $"{i}排{i}号";
                btn.Size = new Size(80, 40);
                btn.Margin = new Padding(10); // 按钮之间的间距

                // --- 核心美化 ---
                btn.FlatStyle = FlatStyle.Flat; // 扁平化风格，去掉了默认的3D凸起
                btn.BackColor = Color.White; // 默认白底
                btn.ForeColor = Color.Black; // 黑字
                btn.FlatAppearance.BorderColor = Color.LightGray; // 边框颜色
                btn.FlatAppearance.BorderSize = 1; // 边框粗细
                btn.Font = new Font("微软雅黑", 9F);
                btn.Cursor = Cursors.Hand; // 鼠标放上去变成小手

                // --- 高级技巧：鼠标悬停变色 ---
                // 我们用 Lambda 表达式给它加事件
                btn.MouseEnter += (s, e) => {
                    Button b = s as Button;
                    b.BackColor = Color.Orange; // 鼠标放上去变橙色
                    b.ForeColor = Color.White;  // 字变白
                };

                btn.MouseLeave += (s, e) => {
                    Button b = s as Button;
                    b.BackColor = Color.White; // 鼠标离开变回白
                    b.ForeColor = Color.Black;
                };

                btn.Click += (s, e) => {
                    MessageBox.Show("你点击了：" + ((Button)s).Text);
                };

                // 把按钮扔进流布局面板
                this.flowLayoutPanel1.Controls.Add(btn);
            }*/











            // 在这里贴你所有的布局代码
            // 比如设置 flowLayoutPanel1 的属性
            this.flowLayoutPanel1.Location = new System.Drawing.Point(383, 44);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(311, 290);
            this.flowLayoutPanel1.TabIndex = 2;

            // 比如设置其他控件
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(154, 337);
            // ...
        }
        #endregion

        private System.Windows.Forms.TreeView tvSchedule;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbTicketType;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblDirector;
        private System.Windows.Forms.Label lblActor;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblStory;
        private System.Windows.Forms.Label lblPrice;
        private GroupBox groupBox1;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private GroupBox groupBox2;
    }
}

