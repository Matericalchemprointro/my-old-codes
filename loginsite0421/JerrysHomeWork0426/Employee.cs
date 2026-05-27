using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JerrysHomeWork0426
{
    /// <summary>
    /// 新建一个员工类
    /// </summary>
    public class Employee
    {
        /// <summary>
        /// 工号后面保证是唯一的
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 名字
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 年龄
        /// </summary>
        public int Age { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public String Gender{ get; set;  }
    }
}
