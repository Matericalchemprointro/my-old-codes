using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductMannagerSys
{
    /// <summary>
    /// 父类抽象类
    /// </summary>
    public abstract class Product
    {
        public string Name { get; set; }    

        public decimal Price { get; set; }

        // 有参数的构造函数
        public Product(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

        // 抽象方法：计算运费
        public abstract decimal CalculateShipping();

        // 普通方法：获取总价（商品价 + 运费）
        public decimal GetTotalCost()
        {
            return Price + CalculateShipping();
        }
    }

    //public void truck() { }
}
