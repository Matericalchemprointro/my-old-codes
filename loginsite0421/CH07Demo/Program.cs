using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CH07Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Fun1();
            Console.ReadKey();
        }

        static void Fun1()
        {
            //实例化一个程序员对象
            teacher t = new teacher();
            t.Name = "jerry";
            t.Gender = "男";
            t.Id = 1221;
            t.Age = 21;

            t.work();
            //实例化一个PM对象
            student pm = new student();
            pm.Name = "jerry";
            pm.Gender = "男";
            pm.Id = 1221;
            pm.Age = 21;

            student hm = new student(1001,"jenny",24,"女");
            teacher Jenny = new teacher(20260426,"Jenny" ,24,"女");
            pm.SayHi();


            List<people>pp = new List<people>() { t, pm ,hm};
            foreach (people item in pp)
            {
                if (item is student ) 
                {
                    student ss = item as student;
                    Console.WriteLine($"我是学生我叫{ss.Name}");
                    ss.SayHi();
                }
                if (item is teacher)
                {
                    teacher tt = (teacher)item ;//这里也可以直接用一个小括号里面填上teaher来替代as teacher
                    Console.WriteLine($"我是学生我叫{tt.Name}");
                    tt.work();
                }
            }
        }
    }
}
