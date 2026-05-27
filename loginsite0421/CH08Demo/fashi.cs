using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CH08Demo
{
    public  class fashi:hero
    {

        // 无参构造
        public fashi() : base() { }

        // 带参构造，调用父类构造
        public fashi(int id, string name, int prize, string description)
            : base(id, name, prize, description) { }

        // 10. 重写Role方法
        public override void Role()
        {
            Console.WriteLine($"{NAME}（法师）的职责：强力输出中路进攻");
        }
    }
}
