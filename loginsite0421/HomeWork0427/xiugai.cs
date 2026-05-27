using System;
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
    public partial class xiugai : Form
    {
        //如果修改和dgv不是在同一个页面上就要用一个字段或变量存储

        //定义一个变量来存储传进来的列表
        private List<Employee> currentlist;

        //修改构造函数增加一个List参数
        public xiugai(List<Employee> list1)
        {
            InitializeComponent();
            this.currentlist = list1;
        }






        public xiugai()
        {
            InitializeComponent();
            //新建的初始化方法自定义
            InitForm();
        }

        private void InitForm()
        {
            //给性别下拉框添加选项
            cbSex.Items.AddRange(new string[] { "男", "女" });
            cbSex.SelectedIndex = 0;//初始化索引为0

            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cbSex.Text))
            {
                MessageBox.Show("工号不能为空！");
                return;
            }
            /* string currentEditingId = 
             if (string currentEditingId = txtId.Text.Trim()) ;*/
            if (!int.TryParse(txtAge.Text.Trim(), out int age) || age <= 0)
            {
                MessageBox.Show("请输入有效年龄！");
                return;
            }
            }

        private void cbSex_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
