using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductMannagerSys
{
    public  class PhysicalProduct : Product
    {
        // 特有属性：重量
        public double Weight { get; set; }

        // 有参数的构造函数，调用父类构造
        public PhysicalProduct(string name, decimal price, double weight): base(name, price)
        {
            Weight = weight;    
        }

        // 实现抽象方法：按重量算运费（每公斤10元）
        public override decimal CalculateShipping()
        {
            // 注意：double 转 decimal，避免精度问题
            return (decimal)Weight * 10;
        }
    }
}
