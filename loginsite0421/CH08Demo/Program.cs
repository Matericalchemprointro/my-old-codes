using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

/*多态最大的意义：
不用为每个子类单独写方法
不用写大量判断
统一调用，各自实现
代码更少、扩展性更强、更像真实世界逻辑*/

//同一类型的对象调用同一方法产生的不同结果叫多态
//使用base关键字调用父类成员，使用this关键字调用当前类成员
//子类在调用父类构造函数时先执行父类构造函数再执行自身的构造函数
//子类重写父类的虚方法，调用时会隐藏父类的虚方法
//子类用override关键字重写
//比如：public teacher（6个）：base（5个）多出来的一个需要在小括号后的大括号加this.Pay=pay


namespace CH08Demo
{
    public  class Program
    {
        static void Main(string[] args)
        {
            Fun1();
            Console.ReadLine();
            Console.ReadKey();
        }

        static void Fun1()
        {// 13. 实例化6个英雄
            cike a1 = new cike(001, "兰陵王",  13888,"刺客");
            cike a2 = new cike(002, "荆轲", 13888,"刺客" );
            fuzhu s1 = new fuzhu(003, "蔡文姬", 13888,"辅助");
            fuzhu s2 = new fuzhu(004, "明世隐", 13888, "辅助");
            fashi m1 = new fashi(005, "妲己", 13888, "法师");
            fashi m2 = new fashi(006, "安琪拉", 13888, "法师");

            // 14. 存入List集合
            List<hero> heroList = new List<hero>() { a1, a2, s1, s2, m1, m2 };

            // 多态调用：遍历集合，自动执行对应子类的Role方法
            
            foreach (hero hero in heroList)
            {
                Console.WriteLine($"英雄：{hero.NAME}，价格：{hero.PRIZE}");
                hero.Role();
                Console.WriteLine("-----------------------");
            }

            

        }
    }
}
