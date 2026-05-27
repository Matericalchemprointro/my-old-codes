using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp3
{
    /// <summary>
    /// 接口与：关键字interface，也就把原来的class改成interface，允许被多继承的一个方法或者说一个动作
    /// 
    /// </summary>
    public interface IFunctionInterface
    {
        void PowerOn();//通电打开

        void PowerOff();//断电关闭

    }
}
