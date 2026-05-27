using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTicketSystem
{
    public  class TicketUtil:Ticket
    {
        public NormalTicket(ScheduleItem schedule, Seat seat) : base(schedule, seat) { }

        public override decimal CalcPrice()
        {
            return Schedule.Movie.Price; // 原价
        }
    }
}
