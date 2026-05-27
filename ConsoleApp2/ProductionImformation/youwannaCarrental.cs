using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProductionImformation
{
    public partial class youwannaCarrental : Form
    {
        public youwannaCarrental()
        {
            InitializeComponent();
            initdata();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        //用于存储所有可租车辆，且必须是父类的
        List<RentalCarImformation> allAvailableCars = new List<RentalCarImformation>();
        // 2. 已租车辆池，父类列表
        public static List<RentalCarImformation> rentedCars = new List<RentalCarImformation>();
        /// <summary>
        /// 汽车款式集合
        /// </summary>
        List<Car> DreamCar = new List<Car>();
        List<Truck>dreamcar= new List<Truck>();
        /// <summary>
        /// 初始化数据的方法
        /// </summary>
        public void initdata()
        {
            Car dc1 = new Car("CAR","RED",250,"dk1234",3,15,15,"kjjl",15);
            Car dc2 = new Car("CAR", "RED", 250, "dk1234", 3, 15, 15, "kjjl",15);
            Car dc3 = new Car("CAR", "RED", 250, "dk1234", 3, 15, 15, "kjjl",15);
            Car dc4 = new Car("CAR", "RED", 250, "dk1234", 3, 15, 15, "kjjl",15);
            DreamCar.Add(dc1);
            DreamCar.Add(dc2);
            DreamCar.Add(dc3);
            DreamCar.Add(dc4);

            Truck tc1 = new Truck("Truck", "RED", 250, "dk1234", 3, 15, 15, "kjjl", 15);
            Truck tc2 = new Truck("Truck", "RED", 250, "dk1234", 3, 15, 15, "kjjl", 15);
            Truck tc3 = new Truck("Truck", "RED", 250, "dk1234", 3, 15, 15, "kjjl", 15);
            Truck tc4 = new Truck("Truck", "RED", 250, "dk1234", 3, 15, 15, "kjjl", 15);
            dreamcar.Add(tc1);
            dreamcar.Add(tc2);
            dreamcar.Add(tc3);
            dreamcar.Add(tc4);

            //通过循环加入所有可以租用的车
            foreach (var c in DreamCar)
            {
                allAvailableCars.Add(c);
            }
            foreach (var t in dreamcar)
            {
                allAvailableCars.Add(t);
            }

        }

        public void youwannaCarrental_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = allAvailableCars;//加载列表的数据源到这个页面的dgv控件上，要在窗体加载页面写这项代码
            dataGridView2.DataSource = rentedCars;
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = allAvailableCars;
            MessageBox.Show("刷新成功");
        }

        /// <summary>
        /// 确定租用按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnrent_Click(object sender, EventArgs e)
        {
            // 1. 校验：是否选择了车辆
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择一辆要租的车");
                return;
            }

            // 2. 校验：是否输入了租用者姓名
            if (string.IsNullOrWhiteSpace(txtUser.Text))
            {
                MessageBox.Show("请输入租用者姓名");
                return;
            }

            // 3. 获取选中的车辆对象
            // 注意：因为绑定了数据源，SelectedRows[0].DataBoundItem 就是我们要的 Car 对象
            RentalCarImformation selectedCar = (RentalCarImformation)dataGridView1.SelectedRows[0].DataBoundItem;

            // 4. 业务逻辑：移动数据
            // 4.1 添加到已租列表
            rentedCars.Add(selectedCar);

            // 4.2 从可租列表中移除
            allAvailableCars.Remove(selectedCar);

            // 5. 提示成功
            MessageBox.Show($"成功租出：{selectedCar.Name} 给 {txtUser.Text}");

            // 6. 刷新界面显示
            // 重新绑定数据源，让界面更新
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = allAvailableCars;

            // 清空输入框
            txtUser.Clear();
        }

        private void btnleave_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnnew2_Click(object sender, EventArgs e)
        {
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = rentedCars;
            MessageBox.Show("刷新成功");
        }

        private void txtrentdate_TextChanged(object sender, EventArgs e)
        {

        }

        private void btncheckout_Click(object sender, EventArgs e)
        {

            // 1. 检查是否选中了行
            if (dataGridView2.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选中要还的车辆！");
                return;
            }

            // 2. 获取选中行的数据（直接从格子里取，最简单！）
            DataGridViewRow row = dataGridView2.SelectedRows[0];

            // 假设你的列名分别是：车型, 租赁天数, 日租金, 载重（请根据你实际的列名修改！）
            string carType = row.Cells["车型"].Value.ToString(); // 比如 "轿车" 或 "卡车"
            int days = Convert.ToInt32(row.Cells["租赁天数"].Value);
            decimal dailyRent = Convert.ToDecimal(row.Cells["日租金"].Value);

            // 3. 最简单的计算逻辑（直接写在这里，不用去类里找方法）
            decimal totalMoney = 0;

            if (carType.Contains("轿车"))
            {
                // 轿车算法：3天内全价，超过3天超出部分打折（假设打9折）
                if (days <= 3)
                {
                    totalMoney = days * dailyRent;
                }
                else
                {
                    totalMoney = 3 * dailyRent + (days - 3) * dailyRent * 0.9m;
                }
            }
            else if (carType.Contains("卡车"))
            {
                // 卡车算法：假设载重在Cells["载重"]里，每吨加一点钱（比如加10块），或者按你的具体需求算
                // 这里演示一个简单的：卡车比轿车贵，或者按载重算
                // 假设逻辑：基础算法同轿车 + 载重附加费
                decimal extraLoadCost = 0;

                // 如果表格里有载重这一列
                if (row.Cells["载重"].Value != null && row.Cells["载重"].Value.ToString() != "无")
                {
                    string loadStr = row.Cells["载重"].Value.ToString().Replace("吨", "");
                    double load = Convert.ToDouble(loadStr);
                    extraLoadCost = (decimal)(load * 10); // 假设每吨加10块
                }

                // 基础租金计算（同轿车逻辑，或者你有别的逻辑）
                if (days <= 3)
                {
                    totalMoney = days * dailyRent + extraLoadCost;
                }
                else
                {
                    totalMoney = 3 * dailyRent + (days - 3) * dailyRent * 0.9m + extraLoadCost;
                }
            }

            // 4. 弹出结果
            MessageBox.Show($"还车成功！\n结算金额：{totalMoney} 元");

            // 5. 数据转移（核心步骤：从这个表删掉，加到另一个表）
            // 注意：这里假设你的数据源是 List<Car> 这种强类型列表。
            // 如果你的 dgvRented 是直接 AddRow 进去的（没有数据源），只需要执行第 6 步的 dgv 操作即可。

            // 如果你有全局的 List<Vehicle> allCars 等数据源，记得在这里 Remove 和 Add
            // 如果你只是操作界面，直接操作 DataGridView 即可：

            // 5.1 从“已租”列表里移除这一行
            dataGridView2.Rows.Remove(row);

            // 5.2 如果你想把这辆车显示回“可租”列表（dgvAvailable），你需要重新构建一行加进去
            // 注意：这里只是简单演示，实际可能需要从你的全局 List 里找这辆车再把 Visible 改回来
            // 如果你是用 List 绑定的 DataSource，请调用 RefreshData() 方法刷新两个表格的数据源。
        








        /*// 1. 获取选中的车辆
        if (dataGridView2.SelectedRows.Count > 0)
        {
            // 假设 DataGridView 的数据源是 List<Vehicle>
            DataGridViewRow selectedRow = dataGridView2.SelectedRows[0];

            /// 1. 先获取这一行的数据
            string type = selectedRow.Cells["车型"].Value.ToString(); // 假设你有一列叫“车型”或“类型”
            string plate = selectedRow.Cells["车牌号"].Value.ToString();
            string name = selectedRow.Cells["车名"].Value.ToString();
            int days = Convert.ToInt32(selectedRow.Cells["租赁天数"].Value); // 假设列名叫租赁天数

            Vehicle selectedVehicle = null; // 声明一个父类变量

            // 2. 根据车型判断，创建具体的子类对象
            if (type.Contains("轿车") || type.Contains("Car"))
            {
                // 如果是轿车
                selectedVehicle = new Car()
                {
                    LicensePlate = plate,
                    Name = name,
                    Days = days,
                    // 其他属性...
                };
            }
            else if (type.Contains("卡车") || type.Contains("Truck"))
            {
                // 如果是卡车
                selectedVehicle = new Truck()
                {
                    LicensePlate = plate,
                    Name = name,
                    Days = days,
                    // 其他属性...
                };
            }
                MessageBox.Show($"车辆【{selectedVehicle.Name}】还车成功！\n结算金额：{totalRent:C}", "结算信息");

            // 4. 更新数据源（模拟操作）
            // 假设你有两个列表：rentedList (已租) 和 availableList (可租)
            // 从已租列表中移除
            rentedCars.Remove(selectedVehicle);
            // 添加到可租列表
            allAvailableCars.Add(selectedVehicle);

            // 5. 刷新 DataGridView
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = rentedCars;
        }
        else
        {
            MessageBox.Show("请先选择一辆要归还的车辆。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }*/
    }
    }
}
