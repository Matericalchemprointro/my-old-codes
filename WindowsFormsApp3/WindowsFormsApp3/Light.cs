using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp3
{
    /// <summary>
    /// 灯类的打开和方法的继承
    /// </summary>
    public class Light:IFunctionInterface
    {
        public void PowerOn()
        {
            Console.WriteLine("灯泡打开了，房间亮了");
        }

        public void PowerOff()
        {
            Console.WriteLine("灯泡关闭了，房间暗了");
        }


    }
}
