using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp3
{
    public class Novel : Book
    {
        public Novel() { }

        public Novel(string title, decimal price ,string author):base(title,price)
        {
            this.Author = author;

        }

        public string Author { get; set; }

        /// <summary>
        /// 自有属性 Author（作者）。重写 GetInfo()，返回格式：“[小说] 书名 - 作者”。
        /// </summary>
        /// <exception cref="NotImplementedException">输出格式作者署名</exception>
        public override void GetInfo()
        {
            Console.WriteLine($"这本小说的作者是{this.Author},书名为{this.Title},价格为{this.Price}");
        }
    }
}
