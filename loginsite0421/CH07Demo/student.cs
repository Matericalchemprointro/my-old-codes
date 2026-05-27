using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CH07Demo
{
    public class student:people
    {
        public student (){ }
        public student(int id,string name,int age ,string gender):base(id,name,age,gender) {

        }

        //public student() { }


        public void SayHi()
        {
            Console.WriteLine($"我是一个学生，我的名字{Name},我的性别是{Gender},我的年龄是{Age},我的学号是{Id}");

        }
    }
}
