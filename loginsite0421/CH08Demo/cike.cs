using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CH08Demo
{
    public  class cike:hero
    {
        //刺客的英文单词 Assassin : Hero
        
            // 无参构造
            public cike() : base() { }

            // 带参构造，调用父类构造
            public cike(int id, string name, int prize, string description)
                : base(id, name, prize,description) { }

            // 10. 重写Role方法
            public override void Role()
            {
                Console.WriteLine($"{NAME}（刺客）的职责：打野抓人进攻");
            }
        
    }
}
