using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    /// <summary>
    /// 如果后面要写abstract，那类这里也要写，一共写两个
    /// </summary>
    public abstract class Product
    {
        /// <summary>
        /// 构造函数的写法，先公开，然后带上类的名字，括号里面是传进来的小写的值
        /// 然后定义的大写public变成this，意味着定义的和传输的差异
        /// </summary>
        /// <param name="name"></param>
        /// <param name="price"></param>
        public Product (string name, decimal price)
        {
            this.Name = name;
            this.Price = price;
        }

        public string Name { get; set; }

        public decimal Price { get; set; }

        /// <summary>
        /// 这个抽象的类方法忘记写返回值了，这个单词是商品的运费
        /// </summary>
        /// <returns></returns>
        public abstract decimal CalculateShipping();

        /// <summary>
        /// 这个加的时候带上括号是还没有实现的,但分号不是
        /// </summary>
        /// <returns></returns>
        public decimal GetTotalCost() { return CalculateShipping() + this.Price; }
        //the other write way，public decimal Get(){return this.Price + cal();}
    }
}
