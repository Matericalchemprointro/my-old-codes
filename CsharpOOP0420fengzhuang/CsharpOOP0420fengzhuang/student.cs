using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace CsharpOOP0420fengzhuang
{
    /// <summary>
    /// 封装就是用一个类自己创建出来一个方法，1方便调用2保障隐私安全
    /// 。net是一个平台里面包含有很多种类库和语言，csharp和vb都是
    /// get是获取，在这里的语境是读取属性，set是设置，在这里的语境是写入属性
    /// 
    /// </summary>
    internal class student
    {
        /// <summary>
        /// 写上了get和set就变成了属性，同时有读写的功能
        /// 
        /// </summary>
        public string Name {  get; set; }
        /// <summary>
        /// 这是只读
        /// </summary>
        public char Sex { get;}

        /// <summary>
        /// 这是只写
        /// </summary>
        /*public int Age {
            set
            {this.Age = value; 
            }
        }*/

        /// <summary>
        /// 这是只读的完整版
        /// </summary>
        public string ID
        {
            get
            { return this.Name; }

        }



        public virtual void Study()
        {
            Console.WriteLine($"{Name}正在学习...");
        }
    }



}
