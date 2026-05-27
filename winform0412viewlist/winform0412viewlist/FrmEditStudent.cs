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
    public partial class FrmEditStudent : Form
    {
        public int StudentNo;//定义要修改学生的学号

        /// <summary>
        /// 老师的传参方法，把它设置为公开的可以全部一起传参的项目
        /// </summary>
        public Form1 EditStudent;
        //因为这里获取的如果是int就会影响那边必须是纯数字，所以可以用封装的string
        public string studentName { get; set; }
        public FrmEditStudent()
        {
            InitializeComponent();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*DateTime birthday = DateValue;
            MessageBox.Show($"选中的生日：{birthday:yyyy年MM月dd日}");*/

            // 在这里处理你的业务逻辑
            // 例如：保存到数据库、显示年龄等
        }

        private void txtpwd2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void rbtmale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbtFemale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtGrade_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// 加载中。。。
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FrmEditStudent_Load(object sender, EventArgs e)
        {

        }

        public void ShowInfo()
        {
            
        }

    }
}
