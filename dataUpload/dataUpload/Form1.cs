using dataUpload;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dataUpload
{
    public partial class Form1 : Form
    {

        


        public Form1()
        {
            InitializeComponent();
        }

        student[] stus = new student[10];//创建一个数组内存带限制
        public object listViem1;

        public void initiaData()
        {
            //实例化学生对象
            student stu0 = new student() { studentId = "UU001", studentName = "USAGI", address = "LosAngle", sex = "男" };
            student stu1 = new student() { studentId = "UU002", studentName = "USAGI", address = "Losangle", sex = "男" };
            student stu2 = new student() { studentId = "UU003", studentName = "USAGI", address = "Losangle", sex = "男" };
            student stu3 = new student() { studentId = "UU004", studentName = "USAGI", address = "Losangle", sex = "男" };
            student stu4 = new student() { studentId = "UU005", studentName = "USAGI", address = "Losangle", sex = "男" };
            student stu5 = new student() { studentId = "UU006", studentName = "USAGI", address = "Losangle", sex = "男" };
            student stu6 = new student() { studentId = "UU007", studentName = "USAGI", address = "Losangle", sex = "男" };
            student stu7 = new student() { studentId = "UU008", studentName = "USAGI", address = "Losangle", sex = "男" };
            student stu8 = new student() { studentId = "UU009", studentName = "USAGI", address = "Losangle", sex = "男" };
            student stu9 = new student() { studentId = "UU010", studentName = "USAGI", address = "Losangle", sex = "男" };

            //将数据放入数组
            stus[0] = stu0;
            stus[1] = stu1;
            stus[2] = stu2;
            stus[3] = stu3;
            stus[4] = stu4;
            stus[5] = stu5;
            stus[6] = stu6;
            stus[7] = stu7;
            stus[8] = stu8;
            stus[9] = stu9;
        }
        

        public void bindData()
        {
            //遍历学生数组
            foreach (student  student in stus)
            {
                //实例化列表视图项
                ListViewItem item = new ListViewItem(student.studentId);

                //添加子项
                ListViewItem.ListViewSubItem listViewSubItem = item.SubItems.Add(Text);

                //将项加入到列表
                this.listView1.Items.Add(item);
            }




        }
        private void Form1_Load(object sender, EventArgs e)
        {

            this.initiaData();

            this.bindData();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            //获取姓名关键词是
            string key = this.textBox1.Text.Trim();

            //清空listview
            this.listView1.Items.Clear();

            //遍历学生
            foreach (student stu in this.stus)
            {
                //实例化列表视图项
                ListViewItem item = new ListViewItem(stu.studentId);//不要把listview写成listviem，这个stu不是stus，否则会报错

                //添加子项
                ListViewItem.ListViewSubItem listViewSubItem = item.SubItems.Add(Text);

                //将项加入到列表
                this.listView1.Items.Add(item);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            this.ToString.Text = this.textBox1.Text;
            
        }
    }
}
