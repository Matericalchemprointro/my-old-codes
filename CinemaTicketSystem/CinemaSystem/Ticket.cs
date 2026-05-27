using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaSystem
{
    public abstract class  Ticket
    {

        public ScheduleItem Schedule { get; set; } // 关联的场次
        public Seat Seat { get; set; }             // 关联的座位
        public string Name { get; set; }           // 观众姓名

        public Ticket(ScheduleItem schedule, Seat seat)
        {
            this.Schedule = schedule;
            this.Seat = seat;
        }

        // 抽象方法：计算价格
        public abstract decimal CalcPrice();

        // 打印票据信息
        public virtual void Print()
        {
            string info = $"----------------------\n" +
                          $"电影：{Schedule.Movie.Name}\n" +
                          $"时间：{Schedule.Time}\n" +
                          $"座位：{Seat.Row}排{Seat.Column}号\n" +
                          $"观众：{Name}\n" +
                          $"价格：{CalcPrice():C}\n" + // 调用多态方法计算价格
                          $"----------------------";
            Console.WriteLine(info); // 实际项目中可能是弹窗或打印组件
        }
    }

    public class NormalTicket : Ticket
    {
        public NormalTicket(ScheduleItem schedule, Seat seat) : base(schedule, seat) { }

        public override decimal CalcPrice()
        {
            return Schedule.Movie.Price; // 原价
        }
    }

    // 子类：学生票 (7折)
    public class StudentTicket : Ticket
    {
        public StudentTicket(ScheduleItem schedule, Seat seat) : base(schedule, seat) { }

        public override decimal CalcPrice()
        {
            return Schedule.Movie.Price * 0.7m;
        }
    }

    // 子类：赠票 (免费)
    public class FreeTicket : Ticket
    {
        public FreeTicket(ScheduleItem schedule, Seat seat) : base(schedule, seat) { }

        public override decimal CalcPrice()
        {
            return 0;
        }
    }

}
