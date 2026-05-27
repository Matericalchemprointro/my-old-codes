using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace CinemaSystem
{
    public partial class Form1 : Form
    {
        private List<ScheduleItem> scheduleList; // 所有场次
        private ScheduleItem currentSchedule;    // 当前选中的场次
        private Seat currentSeat;                // 当前选中的座位
        public Form1()
        {
            InitializeComponent();
            // 在这里调用你写的“高级代码”
            // 假设你在 Designer 里写的方法叫 InitializeCustomControls
            InitializeCustomControls();
        }

        // 座位点击事件
        private void BtnSeat_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            currentSeat = (Seat)btn.Tag;

            // 简单的选座逻辑
            MessageBox.Show($"你选择了：{btn.Text}");
        }

        // 购票按钮点击
        private void btnBuy_Click(object sender, EventArgs e)
        {
            if (currentSchedule == null || currentSeat == null) return;

            Ticket ticket = null;

            // 根据下拉框选择创建不同的票对象（多态体现）
            string type = cmbTicketType.SelectedItem.ToString();
            string name = txtName.Text;

            if (type == "普通票")
            {
                ticket = new NormalTicket(currentSchedule, currentSeat);
            }
            else if (type == "学生票")
            {
                ticket = new StudentTicket(currentSchedule, currentSeat);
            }
            else
            {
                ticket = new FreeTicket(currentSchedule, currentSeat);
            }

            ticket.Name = name;

            // 更新座位状态
            currentSeat.Status = SeatStatus.已售;

            // 打印票据
            ticket.Print();

            // 刷新座位显示
            ShowSeats(currentSchedule);

            MessageBox.Show("购票成功！");
        }
        // ==========================================
        // ✅ 把你的代码贴在这里！
        // 也就是 Form1_Load 下面，但在 class 结束的大括号 } 之前
        // ==========================================

        private void ShowSeats(ScheduleItem schedule)
        {
            groupBox2.Controls.Clear(); // 清空旧座位

            // 这里的 5 和 7 最好也从 schedule 里获取，或者写死测试
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    Button btn = new Button();

                    // 假设 schedule.Seats 已经初始化了
                    Seat seat = schedule.Seats[i, j];

                    btn.Text = $"{seat.Row}排{seat.Column}号";
                    btn.Width = 60;
                    btn.Height = 30;
                    btn.Tag = seat; // 把 seat 对象存在按钮里，方便点击时取值
                    btn.BackColor = Color.Yellow; // 默认黄色

                    // 判断状态变色
                    if (seat.Status == SeatStatus.已售)
                    {
                        btn.BackColor = Color.Red;
                        btn.Enabled = false; // 已售禁用点击
                    }

                    // 绑定点击事件（你需要去下面写这个事件）
                    btn.Click += BtnSeat_Click;

                    groupBox2.Controls.Add(btn);
                }
            }
        }

        /*// 你还需要写这个点击事件，不然按钮点了没反应
        private void BtnSeat_Click(object sender, EventArgs e)
        {
            Button clickedBtn = (Button)sender;
            Seat clickedSeat = (Seat)clickedBtn.Tag;

            MessageBox.Show($"你点击了：{clickedSeat.Row}排{clickedSeat.Column}号");
            // 这里写购票逻辑...
        }*/

        private void Form1_Load(object sender, EventArgs e)
        {
            // 1. 加载数据
            // 注意：确保 schedule.xml 已复制到运行目录，或者使用绝对路径
            scheduleList = XmlHelper.LoadSchedule("schedule.xml");
            InitTreeView();

        }

        // 初始化左侧 TreeView
        private void InitTreeView()
        {
            tvSchedule.Nodes.Clear();
            foreach (var item in scheduleList)
            {
                // 父节点：电影名
                TreeNode nodeMovie = new TreeNode(item.Movie.Name);
                nodeMovie.Tag = item; // 将场次对象绑定到 Tag 上，方便取出

                // 子节点：时间
                TreeNode nodeTime = new TreeNode(item.Time);
                nodeTime.Tag = item;

                nodeMovie.Nodes.Add(nodeTime);
                tvSchedule.Nodes.Add(nodeMovie);
            }
        }


        // TreeView 点击事件 - 显示详情和座位
        private void tvSchedule_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag is ScheduleItem)
            {
                currentSchedule = (ScheduleItem)e.Node.Tag;
                ShowMovieInfo(currentSchedule.Movie);
                ShowSeats(currentSchedule);
            }
        }

        // 这是一个示例代码，你需要根据你实际的控件名字（label1, label2...）来修改
        private void ShowMovieInfo(Movie movie)
        {
            if (movie != null)
            {
                // 假设你左边有一堆 Label 用来显示信息
                // 请检查你设计器里的 Label 名字是不是 lblName, lblDirector 等
                lblName.Text = "片名：" + movie.Name;
                lblDirector.Text = "导演：" + movie.Director;
                lblActor.Text = "主演：" + movie.Actor;
                lblType.Text = "类型：" + movie.Type;
                lblStory.Text = "剧情：" + movie.Story;
                lblPrice.Text = "票价：" + movie.Price.ToString();
            }
            else
            {
                // 如果没有选中电影，清空显示
                lblName.Text = "片名：";
                // ... 其他清空逻辑
            }
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
