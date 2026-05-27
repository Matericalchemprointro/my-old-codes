using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionImformation
{
    /// <summary>
    /// 商品类基类-父类
    /// </summary>
    public class Production

    {
        //无参构造函数
        public Production() { }

        //带参构造函数
        public Production(string name,string code,decimal price ,string remark) {
        this.PName = name;
            this.Remark = remark;
            this.PCode = code;
            this.PPrice = price;
        
        }
        
        public string PCode { get; set; }//编号
        public string PName { get; set; }//名称

        public decimal PPrice { get; set; }//价格

        public string Remark {  get; set; }//备注
    }
}
