using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Winform004
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Form2 f2 = new Form2();

        private void btn2_Click(object sender, EventArgs e)
        {
            f2.Show();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            f2.Top -= 10;
        }
    }
}
