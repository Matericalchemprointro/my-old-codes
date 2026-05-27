using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProductionImformation
{
    public class Car : RentalCarImformation
    {
        public Car() { }

        public int laod;
        public int Load{ get; set; }
        public Car(string name, string color, double dailyrent, string licenseno, int rentdata, int rated, int yearofservice, string username,int load) :base(name, color, dailyrent, licenseno, rentdata,  rated, yearofservice, username) 
        {
        this.Load = Load;
        }
        public override decimal Vehicle()
        {
            if (RentData<=3)
            {
                return (decimal)(DailyRent * RentData);
            }
            else
            {
                // 3天以上：前3天全价，超出部分打9折
                decimal baseRent = (decimal)(DailyRent * 3);
                int extraDays = RentData- 3;
                decimal discountedRent = (decimal)(DailyRent * 0.9 * extraDays);
                return baseRent + discountedRent;
            }
        }
    }
}
