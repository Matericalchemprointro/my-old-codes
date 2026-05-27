using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTicketSystem
{
    internal class Seat
    {
        // 枚举：座位状态
        public enum SeatStatus
        {
            空闲,
            已售,
            锁定
        }

        // 座位类
        
            public int Row { get; set; }       // 行号
            public int Column { get; set; }    // 列号
            public SeatStatus Status { get; set; } // 状态

            public Seat(int row, int col)
            {
                this.Row = row;
                this.Column = col;
                this.Status = SeatStatus.空闲;
            }
        
    }
}
