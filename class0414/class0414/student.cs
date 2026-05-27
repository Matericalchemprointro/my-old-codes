using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace class0414
{
    /// <summary>
    /// Represents a student entity.
    /// </summary>
    public class student
    {
        /// <summary>
        /// 性别
        /// </summary>
        public char sex {  get; set; }
        /// <summary>
        /// 名字
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 年龄
        /// </summary>
        public int age { get; set; }

        /// <summary>
        /// Gets or sets the grade value.
        /// </summary>
        public int grade { get; set; } 
    }
}
