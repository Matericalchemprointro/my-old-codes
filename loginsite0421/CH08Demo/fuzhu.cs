using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CH08Demo
{
    public  class fuzhu:hero
    {

        // 无参构造
        public fuzhu() : base() { }

        // 带参构造，调用父类构造
        public fuzhu(int id, string name, int prize, string description)
            : base(id, name, prize, description) { }

        // 10. 重写Role方法
        public override void Role()
        {
            Console.WriteLine($"{NAME}（辅助）的职责：保护队友提供视野");
        }
    }
}
