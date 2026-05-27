using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CH07Demo01
{
    public class PM:Employee
    {
        public PM() { }
        public PM(int id, string name, int age, string sex) { }

        public void work()
        {

            Console.WriteLine($"经理派指工作：{id},名字叫：{name},年龄为：{age},性别为{sex}");

        }

    }
}
