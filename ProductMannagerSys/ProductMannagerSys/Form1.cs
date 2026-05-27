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

namespace ProductMannagerSys
{
    public partial class Form1 : Form
    {
        // 全局变量：存储所有商品的集合
        List<Product> cartList = new List<Product>();
        public Form1()
        {
            
            InitializeComponent();
        }

        private void btnAddPhysical_Click(object sender, EventArgs e)
        {
            AddProduct(new PhysicalProduct("机械键盘", 150, 0.5));

        }

        private void btnAddDigital_Click(object sender, EventArgs e)
        {
            // 创建虚拟商品对象（示例：Windows 激活码，300元）
            AddProduct(new DigitalProduct("Windows 激活码", 300, "XXXX-1234"));
        }

        private void btnShowTotal_Click(object sender, EventArgs e)
        {
            decimal total = 0;
            foreach (var item in cartList)
            {
                total += item.GetTotalCost();
            }
            // 显示在 Label 中
            lblprice.Text = $"订单总价：{total.ToString("C")}";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cartList.Clear(); // 清空集合
            BindListView(); // 刷新 DataGridView
            lblprice.Text = "订单总价："; // 清空总价显示
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        
            // 给控件添加列（只在窗体加载时创建一次）
            dataGridView1.Columns.Add("Name", "商品名称");
            dataGridView1.Columns.Add("Type", "商品类型");
            dataGridView1.Columns.Add("Price", "商品价格");
            dataGridView1.Columns.Add("shipfee", "商品运费");
            dataGridView1.Columns.Add("Total", "商品总价");

            // 可选：禁止用户直接编辑 DataGridView
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        // 添加商品的通用方法
        public void AddProduct(Product product)
        {
            cartList.Add(product);
            BindListView(); // 添加后刷新 DataGridView
        }

        public void BindListView()
        {
            // 清空原有数据
            dataGridView1.Rows.Clear();

            // 遍历集合添加行
            foreach (var item in cartList)
            {
                DataGridViewRow dr = new DataGridViewRow();
                dr.CreateCells(dataGridView1); // 必须调用，初始化 Cells

                dr.Cells[0].Value = item.Name;
                dr.Cells[1].Value = item is PhysicalProduct ? "实物商品" : "虚拟商品";
                dr.Cells[2].Value = item.Price.ToString("C");
                dr.Cells[3].Value = item.CalculateShipping().ToString("C");
                dr.Cells[4].Value = item.GetTotalCost().ToString("C");

                dataGridView1.Rows.Add(dr);
            }
        }
    }
}
