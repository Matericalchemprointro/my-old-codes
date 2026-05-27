using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ca0428002hw
{
    /// <summary>
    ///检查项目类
    /// </summary>
    public class checkSet
    {
        //如果不用重载的情况下这个是默认生成且隐藏的，但是如果用了嗯就要自己输入去
        public checkSet() { }
        /// <summary>
        /// 用重载的方式之后使用只需要输入一行代码
        /// </summary>
        /// <param name="name"></param>
        /// <param name="price"></param>
        /// <param name="remark"></param>
        public checkSet(string name,decimal price ,string remark)
        {
            this.Name = name;
            this.Price = price;
            this.Remark = remark;
        
        }
        /// <summary>
        /// 检查项目的名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 检查项目的价格
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// 这个就是描述的英文单词，因为后面都要带有描述
        /// </summary>
        public string Remark { get; set; }
    }
}
