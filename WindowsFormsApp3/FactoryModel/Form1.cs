using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FactoryModel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btncl_Click(object sender, EventArgs e)
        {
            Factory.CreateDrink("kl").PopDrink();
        }

        private void btnxb_Click(object sender, EventArgs e)
        {
            Factory.CreateDrink("xb").PopDrink();
        }

        private void btnhc_Click(object sender, EventArgs e)
        {
            Factory.CreateDrink("hc").PopDrink();
        }

        private void btnsn_Click(object sender, EventArgs e)
        {
            Factory.CreateDrink("sn").PopDrink();
        }
    }
}
