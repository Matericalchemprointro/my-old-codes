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

//
/*string connString = "server=.;database=MySchool;uid=sa;pwd=sa;"
using(SqlConnection conn = new SqlConnection(connString))
{
    string sql = "select gradeId,gradeName from Grade";
    SqlDataAdapter sda = new SqlDataAdapter(sql, conn);
    sda.Fill(ds, "Grade");//填充表格

    foreach (DataRow dataRow in ds.Tables["Grade"].Rows)
    {
        Console.WriteLine(dataRow["GradeId"] + "\t" + dataRow["GradeName"]);
    }

*/
//}







namespace class0414
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        
        private void Form1_Load(object sender, EventArgs e)
        {
            
            DataSet ds = new DataSet();//創建數據集

            //
          }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // WinForm项目中拖一个DataGridView
            // 代码中直接添加数据
            

        }

        private void fuckof(object sender, LayoutEventArgs e)
        {

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
           /* //获取当前双击之文本框的内容
            string content = this.dataGridView1.NewRowIndex[e.RowIndex].Cells[e.ColumnIndex].ToString();
            //获取当前行中的姓名
            string name = this.dataGridView1.Rows[e.RowIndex].Cells
*/


        
        
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*this.cboGrade.DataSource = ds.Tables["Grade"];
            this.cboGrade.ValueMember = "GradeId";//绑定值的属性
            this.cboGrade.DisplayMember = "GradeName";//绑定显示的文本属性*/

        }

        /// <summary>
        /// 增加一个节点
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            //实例化树状视图节点对象
            TreeNode node = new TreeNode();
            node.Text = this.textBox1.Text.Trim();
            node.ImageIndex = 0;
            node.SelectedImageIndex = 0;
            //将节点加入树中
            this.treeView2.SelectedNode.Nodes.Add(node);

            //清空输入节点名称的文本框
            this.textBox1.Text = null;
        }


        /// <summary>
        /// 在选中的节点中增加一个子节点
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click(object sender, EventArgs e)
        {
            //防止如果没有选中节点的时候会报错
            if (this.treeView2.SelectedNode == null) return;

            //实例化树状视图节点对象
            TreeNode node = new TreeNode();
            node.Text = this.textBox1.Text.Trim();

            node.ImageIndex = 1;
            node.SelectedImageIndex = 1;

            //将节点加入树中
            this.treeView2.Nodes.Add(node);

            //清空输入节点名称的文本框
            this.textBox1.Text = null;

        }

        /// <summary>
        /// 清空这个treeview的所有包括根节点和子节点
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button3_Click(object sender, EventArgs e)
        {
            this.treeView2.Nodes.Clear();
        }

        /// <summary>
        /// 删除选中的节点
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button4_Click(object sender, EventArgs e)
        {
            //防止报错的处理
            if (this.treeView2.SelectedNode == null) return;
            //清空选中的节点
            this.treeView2.SelectedNode.Remove();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //防止报错的处理
            if (this.treeView2.SelectedNode == null) return;
            //清空选中节点的子节点，这里用的是clear是清理，上面用的移除是Remove
            this.treeView2.SelectedNode.Nodes.Clear();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.treeView2.ExpandAll();//展开所有的这个tree view中节点
            //this.treeView2.CollapseAll();//取消所有展开显示的方法
        }

        private void button7_Click(object sender, EventArgs e)
        {
            int level = treeView2.SelectedNode.Level;
            MessageBox.Show("你选择的节点深度为：" + level);//节点の深度查看
        }
    }
}
