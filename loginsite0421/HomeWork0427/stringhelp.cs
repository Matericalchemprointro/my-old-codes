using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork0427
{
    public static class stringhelp//（上来就必须要把私有的改成公共的和静态的类）
    {
        /// <summary>
        /// 扩张方法
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static int GetWordCount(this string s)
        {
            return s.Split(new char[] { ' ', ',', '.' }, StringSplitOptions.RemoveEmptyEntries).Length;

        }
    }
}
