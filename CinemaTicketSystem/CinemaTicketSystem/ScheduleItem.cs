using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTicketSystem
{
    /// <summary>
    /// 放映场次类
    /// </summary>
    public class ScheduleItem
    {
        public Movie 关联Movie对象 { get; set; }
        public DateTime 放映时间 { get; set; }
        public string 影厅名称 { get; set; }

        // 这个场次对应的座位图 (例如 10x10 的二维数组)
        public Seat[,] 座位图 { get; set; }

        public ScheduleItem(Movie movie, DateTime time, string hall)
        {
            关联Movie对象 = movie;
            放映时间 = time;
            影厅名称 = hall;
            // 初始化座位图，例如 10行 10列
            座位图 = new Seat[10, 10];
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    座位图[i, j] = new Seat(i, j);
                }
            }
        }
    
}
}
