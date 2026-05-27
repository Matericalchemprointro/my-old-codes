using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpOOP0420fengzhuang
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 测试代码

            
                student s = new student { Name = "张三"};//设置了只写属性Name，Sex和ID是只读属性，无法设置
                s.Study(); // 输出：张三正在学习...

                VIPstudent vs = new VIPstudent
                {
                    Name = "李四",
             
                    PrivilegeLevel = "黄金"
                };
                vs.Study(); // 输出：李四(VIP:黄金)正在高级课程学习中...
                vs.AccessLibrary(); // 输出：VIP学生黄金可以访问图书馆...
            
        }
    }
}
