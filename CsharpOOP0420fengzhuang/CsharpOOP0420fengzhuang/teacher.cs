using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpOOP0420fengzhuang
{
    public  class teacher
    {
        /// <summary>
        /// 这是公开的，在其他的程序集中也可以使用，比如书在同一个解决方案里面的其他项目中也可以使用
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 这是私有的，只有在这个类里面可以使用
        /// </summary>
        private int Age { get; set; }
        /// <summary>
        /// 这是受保护的，只有在这个类和继承这个类的子类里面可以使用，子类和父类的选择是后面继承的知识点
        /// </summary>
        protected char Sex {
            get; set; 
        }
        /// <summary>
        /// 这是在同一个程序集里面可以使用，比如在同一个解决方案里面的其他项目中不可以使用
        /// </summary>
        internal int ID { get; set; }

        /// <summary>
        /// 这是在受保护的基础上加上了程序集的限制，只有在这个类和继承这个类的子类里面可以使用，
        /// 并且是在同一个程序集里面可以使用，比如在同一个解决方案里面的其他项目中不可以使用
        /// 创建一个子类的方法也是在右边的解决方案资源管理器里面右键点击这个类，
        /// 不要在 student 上右键找“创建子类”，而是：项目 → 添加 → 新建类 → 修改为 class XXX : student
        /// 创建一个类然后在类的后面加上冒号和父类的名字
        /// 然后要using这个类所在的命名空间才能进行
        /// </summary>
        protected internal string Address { get; set; }





    }
}
