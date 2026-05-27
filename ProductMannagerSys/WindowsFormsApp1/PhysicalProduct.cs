using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class PhysicalProduct : Product
    {
        public double Weight {  get; set; }

        /// <summary>
        /// 构造函数以及继承的父类，父类的只需要在base后面写，自身独有的需要从新赋值
        /// </summary>
        /// <param name="name">商品名称</param>
        /// <param name="price">商品价格</param>
        /// <param name="weight">商品重量</param>
        public PhysicalProduct(String name,  decimal price,double weight) : base(name, price)
        {
            Weight = weight;
        }
        /// <summary>
        /// 计算式用decimal，把原先用double定义的重量在这里用一个括号强制转换，
        /// 如果没有this会提示上下文不存在
        /// </summary>
        /// <returns>实物商品运费</returns>
        public override decimal CalculateShipping()
        {
            return (decimal)this.Weight * 10;
        }
    }
}
