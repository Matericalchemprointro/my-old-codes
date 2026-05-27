using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaSystem
{
    // 定义座位的状态（枚举）
    public enum SeatStatus
    {
        空闲,   // 可以买
        已售,   // 卖出去了
        锁定    // 正在结算中
    }

    // 定义座位类 (这就是你缺失的部分！)
    public class Seat
    {
        public int Row { get; set; }      // 第几行
        public int Column { get; set; }   // 第几列
        public SeatStatus Status { get; set; } // 当前状态

        // 构造函数
        public Seat(int row, int column)
        {
            this.Row = row;
            this.Column = column;
            this.Status = SeatStatus.空闲; // 默认初始化为空闲
        }
    }
    public class ScheduleItem
    {
        public Movie Movie { get; set; }          // 该场次放映的电影
        public string Time { get; set; }          // 放映时间
        public Seat[,] Seats { get; set; }        // 该场次的座位图 (二维数组)

        public ScheduleItem()
        {
            // 初始化座位，假设影厅是 5行 7列
            Seats = new Seat[5, 7];
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    Seats[i, j] = new Seat(i + 1, j + 1);
                }
            }
        }
    }
}
