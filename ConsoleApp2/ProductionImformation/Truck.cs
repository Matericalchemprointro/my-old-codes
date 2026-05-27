using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionImformation
{
    public class Truck : RentalCarImformation
    {
        public int laod;
        public int Load { get; set; }
        public Truck(string name, string color, double dailyrent, string licenseno, int rentdata, int rated, int yearofservice, string username, int load) : base(name, color, dailyrent, licenseno, rentdata, rated, yearofservice, username)
        {
            this.Load = Load;
        }
        /// <summary>
        /// 轿车的价格计算方法:30天以内(含30)按日租金计算,30天以上超出部分:每天增加日租金10%
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public override decimal Vehicle()
        {
            // 先调用轿车的计算逻辑（3天规则）
            if (RentData <= 3)
            {
                return (decimal)(DailyRent * RentData);
            }
            else
            {
                // 3天以上：前3天全价，超出部分打9折
                decimal baseRent = (decimal)(DailyRent * 3);
                int extraDays = RentData - 3;
                decimal discountedRent = (decimal)(DailyRent * 0.9 * extraDays);
                // 如果是卡车，增加载重费用（载重每吨增加日租金10%）
                // 假设是按天数计算的，总价增加
                decimal loadSurcharge = baseRent * (Load * 0.1m);

                return baseRent + loadSurcharge;
            }

                
        }
    }
}
