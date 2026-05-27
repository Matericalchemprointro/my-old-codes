using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp3
{
    public abstract class Book
    {

        public Book() { }
        
        public Book(string title,decimal price )
        { 
          this.Title = title;
         this .Price = price;
        }
        public string Title { get; set;  }
        /// <summary>
        /// 父类图书的价格
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 抽象方法：GetInfo()，用于返回图书的详细信息字符串。
        /// </summary>
        public abstract void GetInfo();
    }
}
