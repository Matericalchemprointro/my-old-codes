using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace winform0412viewlist
{
    public partial class Form1 : Form
    {
        public int StudentNo;//定义要修改学生的学号
        private object cboGrade;

        public Form1()
        {
            InitializeComponent();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //创建两个分组
            ListViewGroup listViewGroup1 = new ListViewGroup();//
            ListViewGroup listViewGroup2 = new ListViewGroup();

            //将组加入到listview
            this.listView1.Groups.AddRange(new ListViewGroup[] { listViewGroup1, listViewGroup2 });

            //创建列表视图项
            ListViewItem lviItem1 = new ListViewItem("1001",0,listViewGroup1);
            //添加子项
            lviItem1.SubItems.AddRange(new string[] { "西门庆","男","35","5609-6786"  });
            //将列表视图项添加到列表空间中
            this.listView1.Items.Add(lviItem1);

            //创建列表视图项
            ListViewItem lviItem2 = new ListViewItem("1002", 1, listViewGroup1);
            //添加子项
            lviItem2.SubItems.AddRange(new string[] { "花子虚", "男", "50", "5609-6786" });
            //将列表视图项添加到列表空间中
            this.listView1.Items.Add(lviItem2);

            //创建列表视图项
            ListViewItem lviItem3 = new ListViewItem("1003", 2, listViewGroup1);
            //添加子项
            lviItem3.SubItems.AddRange(new string[] { "蔡京", "男", "35", "5609-6786" });
            //将列表视图项添加到列表空间中
            this.listView1.Items.Add(lviItem3);

            //创建列表视图项
            ListViewItem lviItem4 = new ListViewItem("1004", 3, listViewGroup2);
            //添加子项
            lviItem4.SubItems.AddRange(new string[] { "潘金莲", "女", "20", "5609-6786" });
            //将列表视图项添加到列表空间中
            this.listView1.Items.Add(lviItem4);

            //创建列表视图项
            ListViewItem lviItem5 = new ListViewItem("1005", 4, listViewGroup2);
            //添加子项
            lviItem5.SubItems.AddRange(new string[] { "李瓶儿", "女", "16", "5609-6786" });
            //将列表视图项添加到列表空间中
            this.listView1.Items.Add(lviItem5);



            #region 用循环生成的名单列表，第二次改成写死的具体名单
            /* for (int i = 0; i < 5; i++)
             {
                 //this.listView1.Columns.Add("列" + (i + 1), 100);//添加列标题，并设置列宽

                 //创建列表视图项
                 ListViewItem LVI = new ListViewItem("1"+i,i);//创建ListViewItem对象，并设置第一列的文本
                 *//*//添加子项
                 LVI.SubItems.Add("张三");//添加第二列的文本
                 LVI.SubItems.Add("男");//添加第三列的文本
                 LVI.SubItems.Add("20");//添加第四列的文本
                 LVI.SubItems.Add("12345678901");//添加第五列的文本*//*
                 //也可以一次性添加多个子项
                 //LVI.SubItems.AddRange(new string[] { "张三", "男", "20", "12345678901" });
                 //也可以设置为动态添加子项
                 LVI.SubItems.AddRange(new string[] { "李四"+i, "女", (20+i).ToString(), "10987654321" });

                 //将ListViewItem对象添加到ListView控件中
                 this.listView1.Items.Add(LVI);

             }*/
            #endregion
        }

        private void 列表ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.listView1.View = View.List;//设置ListView控件的显示方式为列表
        }

        private void 平铺ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.listView1.View = View.Tile;//设置ListView控件的显示方式为平铺
        }

        private void 详细ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.listView1.View = View.Details;//设置ListView控件的显示方式为详细
        }

        private void 大图标ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.listView1.View = View.LargeIcon;//设置ListView控件的显示方式为大图标
        }

        private void 小图标ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.listView1.View = View.SmallIcon;//设置ListView控件的显示方式为小图标
        }

        private void 查看ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.listView1.SelectedItems.Count == 0) { 

                //获取选中的项目数量
                int count = this.listView1.SelectedItems.Count;
                MessageBox.Show(count.ToString());

                //获取选中的学号
                string id = this.listView1.SelectedItems[0].SubItems[0].Text;
                MessageBox.Show(id.ToString());

            }
        }

        private void 删除ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in this.listView1.CheckedItems)
            {
                this.listView1.Items.Remove(item);
            }


        }

        private void 修改ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("请选择要修改学生的信息！");
                return;
            }
            //获取学生学号
            string studentNo = this.listView1.SelectedItems[0].SubItems[0].Text; //替换学号
            FrmEditStudent frm = new FrmEditStudent();
            frm.StudentNo = Convert.ToInt32(studentNo);//将选中的学号传入到编辑界面


            //将学生对象传递给目标窗体的指定字段
           








            //替换名字
            string StudentName = this.listView1.SelectedItems[0].Name;
            frm.studentName = Convert.ToString(StudentName);//如果上面的学号是有英文字母的前缀不要强制转成 int，改用 string 类型
            //同时，请确保 FrmEditStudent 中的 StudentNo 属性是 string 类型
            //逻辑上还不够清晰，两页之间的数据传输？？？
            frm.ShowDialog();
            this.Hide();//如果用户只是需要一个弹框修改一定范围的数据，我为什么要全部让他改了，为什么要隐藏原来的信息而不让他看着改
        }

        private void 作业一ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            homework0413 f = new homework0413();
            f.Show();
            this.Hide();
        }

        private void 作业二ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            homework04132 f = new homework04132();
            f.Show();
            this.Hide();
        }


        /*public void LoadGrade()
        {
            DataTable dt = new DataTable();
            string connString = "server=.;database=MySchool;uid=sa;pwd=sa;";
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string sql = "select gradeId,gradeName from Grade";//
                SqlDataAdapter sda = new SqlDataAdapter(sql, conn);
                sda.Fill(dt);//填充表格

                cboGrade.DisplayMember = "gradeName";//指定下拉列表显示数据的列名
                cboGrade.ValueMember = "gradeId";//指定下拉列表值的列名
                cboGrade.DataSource = dt;//将表格数据绑定到下拉列表的数据源里

            }}*/

    }
}
