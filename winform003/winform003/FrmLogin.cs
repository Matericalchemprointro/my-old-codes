using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace winform003
{
    public partial class FrmLogin : Form
    {
        FrmMain main;

        
        public FrmLogin()
        {
            InitializeComponent();
        }
        

        private void txtUser_TextChanged(object sender, EventArgs e)
        {
            //獲取控件的賬號和密碼
            string userName = this.txtUser.Text;
            string password = this.txtPass.Text;
            //判斷賬號和密碼是否正確
            if (userName == "admin" && password == "123456")
            {
                PublicData.userName = userName;
                PublicData.password = password;//將賬號和密碼保存到(第三方)公共類的靜態字段中
                FrmMain frmMain = new FrmMain();//創建（實例化）主窗體對象
                frmMain.ShowDialog();//顯示主窗體
                this.Hide();//隱藏當前的登錄窗體
            }
        }

        private void txtPass_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblLogin_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 1. 获取用户输入的内容
            string inputUser = txtUser.Text;
            string inputPass = txtPass.Text;

            // 2. 判断账号密码是否正确 (这里先写死，后面你会换成数据库查询)
            if (inputUser == "admin" && inputPass == "123456")
            {
                // 3. 如果正确：

                // (可选) 把账号存到全局变量里，方便主界面显示
                PublicData.userName = inputUser;

                // 实例化主窗体 (假设你的主窗体类名叫 FrmMain)
                FrmMain F = new FrmMain();

                // 显示主窗体
                main.Show();

                // 显示主窗体
                main.Show();

                // 隐藏当前的登录窗体 (不要用 Close()，否则程序会直接退出)
                //this.Hide();
                //先不隐藏，等主界面关闭后再隐藏，这样登录界面就不会直接退出了
            }
            else
            {
                // 4. 如果错误：
                MessageBox.Show("账号或密码错误，请重试！");
            }


            }

        private void btnup_Click(object sender, EventArgs e)
        {
            this.Top = this.Top - 10;
        }

        private void btndown_Click(object sender, EventArgs e)
        {
            this.Top = this.Top + 10;
        }

        private void btnleft_Click(object sender, EventArgs e)
        {
            this.Left = this.Left - 10;
        }

        private void btnrigth_Click(object sender, EventArgs e)
        {
            this.Left = this.Left + 10;
        }
    }
}
