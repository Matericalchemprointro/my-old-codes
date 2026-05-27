using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CH07Demo
{
    public class teacher:people
    {
        public teacher() { }

        public teacher(int id ,string name,int age,string gender):base(id,name,age,gender)
        {
            
        }
        public void work()
        {
            Console.WriteLine($"我是一个老师，我的名字{Name},我的性别是{Gender},我的年龄是{Age},我的工号是{Id}");

        }
    }
}
