using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    /// <summary>
    /// 鼠标接口：包含左键右键的点击功能
    /// </summary>
    public interface IMouse
    {
        //左键点击
        void LeftClick();
        //右键点击
        void RightClick();

    }
}
