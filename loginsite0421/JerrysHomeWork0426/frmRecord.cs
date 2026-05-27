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
    public partial class frmRecord : Form
    {
        public frmRecord()
        {
            public frmRecord(Dictionary<string, AttendanceRecord> records)
        {
            InitializeComponent();
            // 用BindingSource绑定字典数据
            BindingSource bs = new BindingSource();
            bs.DataSource = records.Values;
            dgvRecords.DataSource = bs;
        }
        private void frmRecord_Load(object sender, EventArgs e)
        {

        }
    }
}
