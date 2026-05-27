using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace homework0416
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public List<Person> allPeople = new List<Person>
                {
                    new Person { Id = 1, Name = "西门庆", Gender = "男", Age = 35, Phone = "13800138000" },
                    new Person { Id = 2, Name = "花子虚", Gender = "男", Age = 30, Phone = "13900139000" },
                    new Person { Id = 3, Name = "蔡京", Gender = "男", Age = 60, Phone = "13700137000" },
                    new Person { Id = 4, Name = "潘金莲", Gender = "女", Age = 25, Phone = "13600136000" },
                    new Person { Id = 5, Name = "李瓶儿", Gender = "女", Age = 28, Phone = "13500135000" },
                    new Person { Id = 6, Name = "孟玉楼", Gender = "女", Age = 32, Phone = "13400134000" },
                };

        private void Form1_Load(object sender, EventArgs e)
        {
            // 创建根节点
            TreeNode maleNode = new TreeNode("男");
            TreeNode femaleNode = new TreeNode("女");

            // 按性别分组添加子节点
            foreach (var p in allPeople)
            {
                TreeNode node = new TreeNode(p.Name);
                node.Tag = p; // 关键！把 Person 对象存到 Tag 中，方便后续取用
                if (p.Gender == "男")
                    maleNode.Nodes.Add(node);
                else
                    femaleNode.Nodes.Add(node);
                        }

                        treeView1.Nodes.Clear();
                        treeView1.Nodes.Add(maleNode);
                        treeView1.Nodes.Add(femaleNode);

                        // 初始化 DataGridView 列（可选，也可用 AutoGenerateColumns=true）
                        dataGridView1.AutoGenerateColumns = false;
                        dataGridView1.Columns.Clear();
                        dataGridView1.Columns.Add("编号", "编号");
                        dataGridView1.Columns.Add("姓名", "姓名");
                        dataGridView1.Columns.Add("性别", "性别");
                        dataGridView1.Columns.Add("年龄", "年龄");
                        dataGridView1.Columns.Add("电话", "电话");

            // 设置列绑定（如果用 DataSource 方式）
            // 但这里尤其对少量数据我们用手动添加行的方式更灵活
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            TreeNode selectedNode = e.Node;

            // 如果是叶子节点（即人名节点），且 Tag 是 Person 类型
            if (selectedNode.Tag is Person person)
            {
                // 清空 DataGridView
                dataGridView1.Rows.Clear();

                // 添加一行
                int rowIndex = dataGridView1.Rows.Add();
                dataGridView1.Rows[rowIndex].Cells[0].Value = person.Id;
                dataGridView1.Rows[rowIndex].Cells[1].Value = person.Name;
                dataGridView1.Rows[rowIndex].Cells[2].Value = person.Gender;
                dataGridView1.Rows[rowIndex].Cells[3].Value = person.Age;
                dataGridView1.Rows[rowIndex].Cells[4].Value = person.Phone;
            }
            else if (selectedNode.Level == 0) // 点击“男”或“女”根节点
            {
                // 显示该组所有人
                var groupPeople = allPeople.Where(p => p.Gender == selectedNode.Text).ToList();
                dataGridView1.Rows.Clear();
                foreach (var p in groupPeople)
                {
                    int rowIndex = dataGridView1.Rows.Add();
                    dataGridView1.Rows[rowIndex].Cells[0].Value = p.Id;
                    dataGridView1.Rows[rowIndex].Cells[1].Value = p.Name;
                    dataGridView1.Rows[rowIndex].Cells[2].Value = p.Gender;
                    dataGridView1.Rows[rowIndex].Cells[3].Value = p.Age;
                    dataGridView1.Rows[rowIndex].Cells[4].Value = p.Phone;
                }
            }
        }



    }
}
