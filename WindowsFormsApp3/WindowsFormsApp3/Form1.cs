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

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitListView();
        }


        public void InitListView()
        {
            lvB.Columns.Add("Name", "商品名称");
            lvB.Columns.Add("Price", "商品价格");
            lvB.Columns.Add("PType", "商品类型");
            lvB.Columns.Add("PCalculate", "商品运费");
            lvB.Columns.Add("PTotalCost", "商品总金额");
            lvB.View = View.Details;//试图模式为详细列表

            lvB.Columns[0].Width = 130;
            lvB.Columns[1].Width = 100;
            lvB.Columns[2].Width = 100;
            lvB.Columns[3].Width = 100;
            lvB.Columns[4].Width = 100;

        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        //后面再写一个按钮吧
        /*创建一个灯泡对象
         * var cm = new ControlManager(new Light());
         * cm.Open();
         * cm.Close();
         * 创建一个电脑对象
         * var dp =  new ControlManager(new computer());
         * dp.Open();
         * dp.Close();
         * 
         * 如果需要添加一个功能，可直接像下面这样，而不需要重新写代码
         * Fan f = new Fan();
         * var fs = new ControlManager(f);
         * fs.Open();
         * fs.Close();
         * 
         * 再新建一个可以调节电器的档位的控制管理类
         * var fs2 = new ControlManager2(f);
         * fs2.Level1();
         * fs2.Level2();
         * fs2.Level3();
         * 
         * 
         * 
         * 
         * 
         */
        private void lvB_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
