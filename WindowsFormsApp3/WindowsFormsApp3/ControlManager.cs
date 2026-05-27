using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp3
{
    public class ControlManager
    {
        //定义使用于所有电器的插座
        public IFunctionInterface iFun;
        /// <summary>
        /// 构造函数，调用者告知对什么电器进行操作
        /// </summary>
        /// <param name="_iFun">具体的电器对象</param>
        public ControlManager(IFunctionInterface _iFun) { 
            this.iFun = _iFun;
        
        }

        public void Open()
        {
            iFun.PowerOn();
        }

        public void Close()
        {
            iFun.PowerOff();
        }

    }
}
