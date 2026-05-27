using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace loginsite0421
{
    public partial class FRMsignup : Form
    {
        public FRMsignup()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            //实例化用户对想
            LoginInfo u = new LoginInfo();

            //初始化用户对象，获取用户填入的注册信息
            u.email = txtemail.Text;
            u.Name = txtName.Text;
            u.password = txtpwd.Text;
            u.ID = txtID.Text;

            //将数据存入公共数据类
            PublicData.publicDataList.Add(u);//在公共数据类new一个list作为储存用户的容器
            //应该先把new list打上之后在把new改成public，因为默认是private的，外部无法访问
            //如果不加 static需要先实例化：new PublicData().publicDataList.Add(u)，但这通常不符合做“全局数据缓存”的初衷。
            MessageBox.Show("注册成功请前往登录页面");

        }

        private void btncannel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
