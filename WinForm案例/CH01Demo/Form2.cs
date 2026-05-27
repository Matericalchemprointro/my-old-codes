using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CH01Demo
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            
            // 1. 获取用户在输入框里输入的内容
            string username = txtName.Text; // 假设 textBox1 是账号框
            string password = passInput.Text; // 假设 textBox2 是密码框

            // 2. 开始判断（这里我预设账号是 admin，密码是 123456）
            // 你可以改成任何你想要的账号密码
            if (username == "admin" && password == "123456")
            {
                // 3. 如果账号密码都对
                MessageBox.Show("登录成功！欢迎回来。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 这里可以写登录成功后要跳转的窗口代码
            }
            else
            {
                // 4. 如果账号或密码有一个不对
                MessageBox.Show("账号或密码错误，请重试。", "登录失败", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // 可选：清空密码框，方便用户重输
                passInput.Text = "";
                passInput.Focus(); // 把光标重新定位到密码框
            
        }
    }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
