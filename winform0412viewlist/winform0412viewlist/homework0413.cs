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
    public partial class homework0413 : Form
    {
        public homework0413()
        {
            InitializeComponent();
        }

        private void homework0413_Load(object sender, EventArgs e)
        {
            //创建两个分组
            ListViewGroup listViewGroup1 = new ListViewGroup();//
            ListViewGroup listViewGroup2 = new ListViewGroup();

            //将组加入到listview
            this.listView1.Groups.AddRange(new ListViewGroup[] { listViewGroup1, listViewGroup2 });

            //创建列表视图项
            ListViewItem lviItem1 = new ListViewItem("C盘", 0, listViewGroup1);
            //添加子项
            lviItem1.SubItems.AddRange(new string[] { "本地磁盘", "300G", "50g","系统盘", "5609-6786" });
            //将列表视图项添加到列表空间中
            this.listView1.Items.Add(lviItem1);

            //创建列表视图项
            ListViewItem lviItem2 = new ListViewItem("D盘", 0, listViewGroup1);
            //添加子项
            lviItem2.SubItems.AddRange(new string[] { "本地磁盘", "300G","50G", "系统盘", "5609-6786" });
            //将列表视图项添加到列表空间中
            this.listView1.Items.Add(lviItem2);

            //创建列表视图项
            ListViewItem lviItem3 = new ListViewItem("E盘", 0, listViewGroup1);
            //添加子项
            lviItem3.SubItems.AddRange(new string[] { "本地磁盘", "300G", "50G", "系统盘", "5609-6786" });
            //将列表视图项添加到列表空间中
            this.listView1.Items.Add(lviItem3);

            //创建列表视图项
            ListViewItem lviItem4 = new ListViewItem("D盘", 1, listViewGroup2);
            //添加子项
            lviItem4.SubItems.AddRange(new string[] { "本地磁盘", "300G", "50G", "系统盘", "5609-6786" });
            //将列表视图项添加到列表空间中
            this.listView1.Items.Add(lviItem4);

            //创建列表视图项
            ListViewItem lviItem5 = new ListViewItem("D盘", 1, listViewGroup2);
            //添加子项
            lviItem5.SubItems.AddRange(new string[] { "本地磁盘", "300G", "50G", "系统盘", "5609-6786" });
            //将列表视图项添加到列表空间中
            this.listView1.Items.Add(lviItem5);

            //创建列表
        }
    }
}
