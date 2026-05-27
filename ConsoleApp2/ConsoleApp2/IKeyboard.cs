using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    /// <summary>
    /// 键盘接口：包含打字功能
    /// </summary>
    public interface IKeyboard
    {
        void Type(string content);//打字
    }
}
