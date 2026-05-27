using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConsoleApp2
{
    public partial class PoductImformation : Form
    {
        public PoductImformation()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnRead_Click(object sender, EventArgs e)
        {

        }
        public List<Production> List = new List<Production>();//存放商品数据的集合
        /// <summary>
        /// 添加数据到几盒的按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            //清空原来的历史数据
            listView2.Items.Clear();
            //获取用户输入的信息
            string code = txtNo.Text;
            string name = txtName.Text;
            decimal price = decimal.Parse(txtPrice.Text);
            string remark = txtRemark.Text;

            //创建商品对象p
            Production p = new Production();
            //给商品对象赋值
            p.PCode = code;
            //将商品对象添加到集合中
            List.Add(p);
            //循环变量list集合将所有商品添加到listview上
            foreach (Production pro in List) 
            { 
            
                //创建一个列表项
                ListViewItem item = new ListViewItem(pro.PCode);
                //将pro数据复制给列表项,就是创建列表
                item.SubItems.Add(pro.PName);
                item.SubItems.Add(pro.PPrice.ToString("C"));
                item.SubItems.Add(pro.Remark);

                //将列表项添加到listview项的几个钟
            listView2.Items.Add(item);
            }
        }
    }
}
