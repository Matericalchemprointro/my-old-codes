using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CH07Demo01
{
    public  class Employee
    {
        public Employee() { }
        public Employee(int id,string name ,int age ,string sex ) { }

        public List<Job> WorkList { get; set; } = new List<Job>();
        public int id { get; set; }
        public string name { get; set; }
        public int age { get; set; }
        public string sex { get; set; }

        List<Employee> employees { get; set; }

        // 抽象方法DoWork()，子类必须实现
        public abstract string DoWork();
    }
}
