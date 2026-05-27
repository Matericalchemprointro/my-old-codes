using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CH08Demo
{
    public class hero
    {
        public int ID;
        public string NAME;
        public string DESCRIPTION;
        public int PRIZE;

        public hero() { }//父类无参形式

        public hero(int id, string name, int prize,string description) //父类带参构造函数
        {
            this.ID = id;
            this.NAME = name;
            this.PRIZE = prize;
            this.DESCRIPTION = description;
        }

        //虚方法（必须要跟实方法对应）写在父类里面
        public virtual void Role()
        {
            Console.WriteLine("输出进攻");
        }
    }
}
