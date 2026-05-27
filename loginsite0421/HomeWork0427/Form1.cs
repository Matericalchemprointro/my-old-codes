using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HomeWork0427
{
    public partial class MainFrm : Form
    {
        public List<Employee> list = new List<Employee>();
        public MainFrm()
        {
            InitializeComponent();
            InitForm();
        }

        private void InitForm()
        {
            /* //给DGV绑定初始数据，初始为空
             dataGridView1.DataSource = new BindingList<Employee>(list);
             //设置列标题但是也可以从设计页面设计*/
            RefreshGrid();//自己去新建一个刷新数据用的方法
            dataGridView1.Columns["Column1"].HeaderText= "工号";
            dataGridView1.Columns["Column2"].HeaderText = "姓名";
            dataGridView1.Columns["Column3"].HeaderText = "姓名";
            dataGridView1.Columns["Column4"].HeaderText = "姓名";

        }
        //用于刷行datagridview 的自定义封装方法
        public void RefreshGrid()
        {
            dataGridView1.DataSource = new BindingList<Employee>(list);

        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //新建一个任务数据
            Employee e1 =new Employee();
            e1.Name = "jerry";
            e1.Gender = "难哄";
            e1.Age = 18;
            e1.Id = "dj001";
            Employee e2 =new Employee();
            e2.Name = "jerry";
            e2.Gender = "难哄";
            e2.Age = 18;
            e2.Id = "dj001";
            Employee e3 = new Employee();
            e3.Name = "jerry";
            e3.Gender = "难哄";
            e3.Age = 18;
            e3.Id = "dj001";
            //有了有参构造函数之后就可以把这一个方法简略的用无数次
            Employee e4 = new Employee("dj004","老六","女",20);

        }

        private void 新增ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //创建新窗体实例
            xiugai newform = new xiugai();
            //显示新窗体
            newform.Show();

            string str = "hello every one";
            int wordCount = str.GetWordCount();


            //方法的重载满足的条件就是一样的名字不一样写法
        }
    }
}
