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
    public partial class FrmMain : Form
    {
        //這是在類裡面，方法的外面定義一個FrmB的對象變量
        FrmB myFrmB;

        public FrmMain()
        {
            InitializeComponent();
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void FrmMain_Load(object sender, EventArgs e)
        {
            this.lblMsg.Text = "welcome"+PublicData.userName;//從公共類的靜態字段中獲取用戶名
        }

        private void lblMsg_Click(object sender, EventArgs e)
        {
            this.lblMsg.Text = "welcome"+this.lblMsg.Text;//從當前窗體的標籤控件中獲取用戶名
        }
    }
}
