using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp3
{
    public class Textbook:Book
    {
        public Textbook() { }

        public Textbook(string title,decimal price,string subject)  : base(title,price)   {
        this.Subject = subject;
        }
        /// <summary>
        /// 子类练习册特有的Subject
        /// </summary>
        public string Subject {  get { return this.Subject; } set { this.Subject = value; } }


        /// <summary>
        /// 自有属性 Subject（学科）。重写 GetInfo()，返回格式：“[教材] 书名 - 学科”。
        /// </summary>
        public override void GetInfo()
        {
            Console.WriteLine($"这本教材叫{this.Title},学科是{this.Subject},价格为{this.Price}");
        }
    }
}
