using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace winform0412viewlist
{
    public partial class homework04132 : Form
    {
        public homework04132()
        {
            InitializeComponent();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void homework04132_Load(object sender, EventArgs e)
        {
            //创建两个分组
            ListViewGroup listViewGroup1 = new ListViewGroup();//
            ListViewGroup listViewGroup2 = new ListViewGroup();

            //将组加入到listview
            this.listView1.Groups.AddRange(new ListViewGroup[] { listViewGroup1, listViewGroup2 });

            //创建列表视图项
            ListViewItem lviItem1 = new ListViewItem("GCKJ20240101", 0, listViewGroup1);
            //添加子项
            lviItem1.SubItems.AddRange(new string[] { "使用Stratch开发桌面小游戏", "高旭辉", "游戏开发" });
            //将列表视图项添加到列表空间中
            this.listView1.Items.Add(lviItem1);

            //创建列表视图项
            ListViewItem lviItem2 = new ListViewItem("GCKJ20240102", 0, listViewGroup1);
            //添加子项
            lviItem2.SubItems.AddRange(new string[] { "使用HTML/CSS开发静态网站", "陈凯", "软件开发" });
            //将列表视图项添加到列表空间中
            this.listView1.Items.Add(lviItem2);

            //创建列表视图项
            ListViewItem lviItem3 = new ListViewItem("GCKJ20240103", 0, listViewGroup1);
            //添加子项
            lviItem3.SubItems.AddRange(new string[] { "使用jQuery开发网页小游戏", "陈凯", "游戏开发" });
            //将列表视图项添加到列表空间中
            this.listView1.Items.Add(lviItem3);

            //创建列表视图项
            ListViewItem lviItem4 = new ListViewItem("GCKJ20240104", 1, listViewGroup2);
            //添加子项
            lviItem4.SubItems.AddRange(new string[] { "使用winForm开发桌面应用程序", "陈凯", "软件开发" });
            //将列表视图项添加到列表空间中
            this.listView1.Items.Add(lviItem4);

            //创建列表视图项
            ListViewItem lviItem5 = new ListViewItem("GCKJ20240105", 1, listViewGroup2);
            //添加子项
            lviItem5.SubItems.AddRange(new string[] { "使用python开发网络爬虫应用程序", "高旭辉", "软件开发" });
            //将列表视图项添加到列表空间中
            this.listView1.Items.Add(lviItem5);
        }
    }
}
