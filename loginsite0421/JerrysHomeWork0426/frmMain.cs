using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JerrysHomeWork0426
{
    public partial class frmMain : Form
    {
        private DataManager dataManager = new DataManager();
        public frmMain()
        {
            InitializeComponent();
            // 初始化DataGridView绑定
            dgvEmployees.DataSource = dataManager.Employees;
            cboGender.Items.AddRange("男", "女");
        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("工号和姓名不能为空！");
                return;
            }

            Employee emp = new Employee
            {
                Id = txtId.Text,
                Name = txtName.Text,
                Age = int.TryParse(txtAge.Text, out int age) ? age : 0,
                Gender = cboGender.Text
            };

            if (dataManager.AddEmployee(emp))
            {
                MessageBox.Show("添加成功！");
                ClearInputs();
            }
            else
            {
                MessageBox.Show("工号已存在，添加失败！");
            }
        }

        private void cboGender_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow?.DataBoundItem is Employee emp)
            {
                if (MessageBox.Show("确定要删除吗？", "确认", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    dataManager.DeleteEmployee(emp);
                }
            }
        }

        private void btnQuery_Click(object sender, EventArgs e)
        {
            string keyword = txtId.Text.Trim();
            var result = dataManager.QueryEmployees(keyword);
            dgvEmployees.DataSource = new BindingList<Employee>(result);
        }

        private void 签到ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow?.DataBoundItem is Employee emp)
            {
                if (dataManager.SignIn(emp.Id, emp.Name))
                    MessageBox.Show("签到成功！");
                else
                    MessageBox.Show("今天已经签到过了！");
            }
        }

        private void 签退ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow?.DataBoundItem is Employee emp)
            {
                if (dataManager.SignOut(emp.Id))
                    MessageBox.Show("签退成功！");
                else
                    MessageBox.Show("请先签到再签退！");
            }
        }

        private void btnViewRecord_Click(object sender, EventArgs e)
        {
            frmRecord frm = new frmRecord(dataManager.AttendanceRecords);
            frm.ShowDialog();
        }
    }
}
