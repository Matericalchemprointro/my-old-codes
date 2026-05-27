using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp3
{
    public class Computer:IFunctionInterface
    {
        public void PowerOn()
        {
            Console.WriteLine("电脑打开了，进入Windows系统");
        }

        public void PowerOff()
        {
            Console.WriteLine("电脑断电了，关机了");
        }
    }
}
