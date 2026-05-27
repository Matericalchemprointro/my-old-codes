using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CH07Demo01
{
    public  class SE:Employee
    {
        public SE() { }
        public SE(int id, string name, int age, string sex) :base (){ }


        public void work()
        {
            foreach (var item in name)
            {
                
            }

             public override string DoWork()
        {
            string report = $"\n【SE工作汇报】员工：{name}（工号：{id}）\n";
            report += $"年龄：{age}，性别：{sex}，受欢迎度：{Popularity}\n";
            report += "负责的工作项：\n";

            // 遍历WorkList，输出每个工作项的信息
            if (WorkList.Count == 0)
            {
                report += "  暂无工作项\n";
            }
            else
            {
                foreach (var job in WorkList)
                {
                    report += $"  - {job.Name}：{job.Description}\n";
                }
            }

            return report;
        }

        Console.WriteLine($"员工汇报工作：{id},名字叫：{name},年龄为：{age},性别为{sex}");

        }
    }


    
}
