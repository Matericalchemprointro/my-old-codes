using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        //定义数据集，模拟数据库
        List<Student> Allstudents = new List<Student>();
        public void initstudent ()//静态里面只能使用静态的列表
        {
            Student student1 = new Student(10086, "潘金莲", "女", DateTime.Parse("2028-01-02"));//datatime类型要把用转化的方法
            Student student2 = new Student(10086, "潘金莲", "女", DateTime.Parse("2028-01-02"));//把字符串强行转换成日期类型
            Student student3 = new Student(10086, "潘金莲", "女", DateTime.Parse("2028-01-02"));
            Student student4 = new Student(10086, "潘金莲", "女", DateTime.Parse("2028-01-02"));
            Student student5 = new Student(10086, "潘金莲", "女", DateTime.Parse("2028-01-02"));
            Student student6 = new Student(10086, "潘金莲", "女", DateTime.Parse("2028-01-02"));
            Allstudents.AddRange(new  Student[] {student1, student2, student3, student4, student5, student6});
            dataGridView1.DataSource = Allstudents;
            foreach (var s in Allstudents)
            {
                
            }
        }
        public Form1()
        {
            InitializeComponent();  //初始化系统控件不要放在下面
            //初始化dataGirdView列表
            initstudent();
            var cbs = panel1.Controls.OfType<CheckBox>().ToList();//获取所有复选框
            checkBox1.CheckedChanged += (sender, e) =>//使用lambda表达式的格式，绑定事件
            {
                foreach (var item in cbs)
                {
                    item.Checked = checkBox1.Checked;//checkBox1是全选框控件
                }

            };
        }

        /// <summary>
        /// 通过性别查询一批学生
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSearchSex_Click(object sender, EventArgs e)
        {
            //或者按照老师的方法，可以不用特别定义一个字符串
            dataGridView1.DataSource = Allstudents.FindAll((s) => s.Sex == (rbntFemale.Checked ? "女" : "男"));

            // 逻辑：如果 rbtnMale 的 Checked 为 true，则筛选 Sex 为 "男" 的学生；否则筛选 "女"
            //string targetSex = rbtnMale.Checked ? "男" : "女";//这是个，目标的性别的布尔值，表示按钮是否被点亮
            //dataGridView1.DataSource = Allstudents.FindAll(s => s.Sex == targetSex);

            //这是直接关联字符串的方法，没得在界面上通过勾选性别筛选
            //dataGridView1.DataSource = Allstudents.FindAll((s) => { return s.Sex == "女"; });
            //lambda表达式是整体包在一个小括号里面的，里面的小括号意思是随机命名，大括号是条件和返回值

            //之前是格式写错了,是有两层括号的
            //dataGridView1.DataSource = Allstudents.FindAll((s) => s.Sex == "");
        }

        /// <summary>
        /// 通过名字中的一个字查询一些人的结果
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSearchName_Click(object sender, EventArgs e)
        {
            //Contains的作用是只需要名字里只包含你输入的一个字符即可查询一批同姓的人
            dataGridView1.DataSource = Allstudents.FindAll((s) => s.Name.Contains(txtName.Text));
        }

        /// <summary>
        /// 查找第一个女学生的名字按钮，并使用messagebox弹框输出
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnFFF_Click(object sender, EventArgs e)
        {
            //这里没用FindAll是因为只需要利用程序的原理找到一个直接输出即可
            var firstGirl = Allstudents.Find((s) => s.Sex == "女");
            if(firstGirl != null)
            {
                //第一次没有在firstGril后面加上输出的是她的名字
                MessageBox.Show($"第一个女学生的名字为{firstGirl.Name}");
            }
            else
            {
                MessageBox.Show($"没有找到有女学生！");
            }
        }

 
    }
}
