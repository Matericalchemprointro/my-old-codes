using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductMannagerSys
{
    public  class DigitalProduct:Product
    {
        // 特有属性：密钥
        public string LicenseKey { get; set; }

        // 有参数的构造函数，调用父类构造
        public DigitalProduct(string name, decimal price, string licenseKey)
            : base(name, price)
        {
            LicenseKey = licenseKey;
        }

        // 实现抽象方法：虚拟商品免运费
        public override decimal CalculateShipping()
        {
            return 0;
        }
    }
}
