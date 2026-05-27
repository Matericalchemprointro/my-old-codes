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
    public partial class form1 : Form
    {
        public form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.btnTarget.Enabled =!this.btnTarget.Enabled;//通过取反的方式来实现按钮的启用和禁用
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            this.btnTarget.Visible = !this.btnTarget.Visible;//通过取反的方式来实现按钮的显示和隐藏
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.btnTarget.Text = this.btnTarget.Text == "目标按钮" ? "按钮被点击了" : "目标按钮";//通过三元运算符来实现按钮文本的切换
        }

        private void btnTarget_Click(object sender, EventArgs e)
        {
            MessageBox.Show("目标按钮被点击了！"+this.btnTarget.Text);//当目标按钮被点击时，弹出一个消息框,显示我写进去的文本当前按钮的文本

        }

        private void test1(object sender, EventArgs e)
        {
            MessageBox.Show("你说你爱我拿什么来爱我！" + this.btnTarget.Text);
        }
        private void test2(object sender, EventArgs e)
        {
            MessageBox.Show("拿嘴巴来说说就可以了吗开什么空头支票！" + this.btnTarget.Text);
        }
        private void test3(object sender, EventArgs e)
        {
            MessageBox.Show("别闹了大家都是成年人我只想看你实实在在给我什么！" + this.btnTarget.Text);
        }
        private void test4(object sender, EventArgs e)
        {
            MessageBox.Show("我只觉得你是爱我不花你的钱爱我懂事听话爱我廉价不用负责！" + this.btnTarget.Text);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.btnTarget.Click += new System.EventHandler(this.test1);
            this.btnTarget.Click += new System.EventHandler(this.test2);
            this.btnTarget.Click += new System.EventHandler(this.test3);
            this.btnTarget.Click += new System.EventHandler(this.test4);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.btnTarget.Click -= new System.EventHandler(this.btnTarget_Click);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.textBox1.ReadOnly=!this.textBox1.ReadOnly;//通过取反的方式来实现文本框的只读和可编辑
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            foreach (var item in this.Controls)//遍历当前窗体的所有控件
            {  
                if (item is CheckBox)//如果当前控件是一个CheckBox
                {
                    ((CheckBox)item).Checked = true;//将所有CheckBox的Checked属性设置为true，全部选中CheckBox
                }
            }
           
        }

        private void button9_Click(object sender, EventArgs e)
        {
            foreach (var item in this.Controls)//遍历当前窗体的所有控件
            {
                if (item is CheckBox)//如果当前控件是一个CheckBox
                {
                    ((CheckBox)item).Checked = false;//将所有CheckBox的Checked属性设置为false，全部取消选中CheckBox
                }
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            foreach (var item in this.Controls)
            {
                if (item is CheckBox)
                {
                    ((CheckBox)item).Checked =!((CheckBox)item).Checked;//通过取反的方式来实现CheckBox的选中和取消选中
                }
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //獲取當前選中的項目
            string item = comboBox1.SelectedIndex.ToString();

        }

        private void form1_Load(object sender, EventArgs e)
        {
            /*//初始化組合框列表項
            this.comboBox1.Items.Add("烏薩奇");
            this.comboBox1.Items.Add("烏薩");
            this.comboBox1.Items.Add("薩奇");

            //設置選中的索引
            this.comboBox1.SelectedIndex = 0;*/

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
           


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void 文本功能區_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            photowall f = new photowall();//创建一个photowall窗体的实例
            f.Show();//显示photowall窗体
            this.Hide();//隐藏当前窗体
        }

        private void 退出ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();//退出应用程序
        }

        private void 最大化ToolStripMenuItem_Click(object sender, EventArgs e)
        {
           this.WindowState = FormWindowState.Maximized;//将当前窗体的WindowState属性设置为Maximized，最大化窗体
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {
            voiceText f = new voiceText();//创建一个voiceText窗体的实例
            f.Show();
            this.Hide();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            dianming f = new dianming();//创建一个dianming窗体的实例
            f.Show();
            this.Hide();    
        }
    }
}
