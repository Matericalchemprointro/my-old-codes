using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CH01Demo
{
    public partial class Frmgame : Form
    {
        public Frmgame()
        {
            InitializeComponent();
        }
        /// <summary>
        /// 把隨機數放在這個公用的事件處理程序中，這樣每次用戶點擊圖片時都會生成一個新的隨機數，從而模擬電腦的出拳。
        /// 公用部分：生成電腦的出拳
        /// </summary>
        Random random = new Random();//創建一個Random對象來生成隨機



        //事件觸發源
        //事件處理程序：當用戶點擊圖片時，彈出對應的消息框
        PictureBox PictureBox = (PictureBox)Sender;//將事件的發送者轉換為PictureBox類型，這樣我們就可以訪問它的屬性和方法

        public static PictureBox Sender { get; private set; }

        
        private void picUser1_Click(object sender, EventArgs e)
        {
            PictureBox PictureBox = (PictureBox)sender;
            #region 用戶出拳 石頭 剪刀 布
            int userChoice = 0; //用戶選擇石頭
            //MessageBox.Show("你點擊了石頭！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);


            if (PictureBox.Name == "picUser1")
            {
                userChoice = 1;
                MessageBox.Show("你點擊了石頭！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (PictureBox.Name == "picUser2")
            {
                userChoice = 2;
                MessageBox.Show("你點擊了剪刀！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (PictureBox.Name == "picUser3")
            {
                userChoice = 3;
                MessageBox.Show("你點擊了布！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            #endregion






            #region
            //烏薩奇出拳 石頭 剪刀 布 報了一點小錯 不需要的對烏薩奇複製，只需要一個computerChoice隨機數就可以了
            int Usagi = random.Next(1, 4); //生成1到3之間的隨機數，分別代表石頭、剪刀和布
            if (Usagi == 1)
            {
                this.picComputer.Image = Image.FromFile("石头.jpg");
                MessageBox.Show("烏薩奇出了石頭", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (Usagi == 2)
            {
                this.picComputer.Image = Image.FromFile("剪刀.jpg");
                MessageBox.Show("烏薩奇出了剪刀", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (Usagi == 3)
            {
                this.picComputer.Image = Image.FromFile("布.jpg");
                MessageBox.Show("烏薩奇出了布", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


            //MessageBox.Show("電腦出拳: " + (Usagi == 1 ? "石頭" : Usagi == 2 ? "剪刀" : "布"), "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);

            //比較用戶和電腦的出拳，判斷勝負
            if (userChoice == 1 && Usagi == 2 || userChoice == 2 && Usagi == 3 || userChoice == 3 && Usagi == 1)
            {

                MessageBox.Show("你贏了！", "結果", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else if (userChoice == Usagi)
            {
                MessageBox.Show("平局！", "結果", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("你輸了！", "結果", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
             #endregion


        private void picUser2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("你點擊了剪刀！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void picUser3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("你點擊了布！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        


        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void picComputer_Click(object sender, EventArgs e)
        {

            //Random Random = new Random();//創建一個Random對象來生成隨機數
            //int Usagi = Next(1, 4);//定義一個變量來存儲烏薩奇的出拳頭，初始值為0

            //if (Usagi == 1)
            //{
            //    this.picComputer.Image = Image.FromFile("石头.jpg");
            //    MessageBox.Show("电脑出拳:石头");

            //}

            //比较
            //if (user == l & Usagi == 2  user == 2 && computer == 3 user == 3 && computer == 1)//用户赢
            //    this.userScore++;
            //this.lbll.Text = this.userScore +”
            //        //MessageBox. Show（"用户赢”)；
            //        elseif(user == computer)//平局
            //        MessageBox.Show(”平局”)；
            //        else
            //    this.computerScore++;
            //this.lbl2.Text = this.computerScore + "
              //MessageBox. Show（”电脑赢”)；

            //if (user == 1 && Usagi == 2 || user == 2 && Usagi == 3 || user == 3 || Usagi == 1) ;//用戶贏
            //this.userScore.Text = (int.Parse(this.userScore.Text) + 1).ToString();//將用戶的分數加1，並更新顯示
            //else if (user == Usagi) ;//平局
            //else//電腦贏

        }
    }

}
