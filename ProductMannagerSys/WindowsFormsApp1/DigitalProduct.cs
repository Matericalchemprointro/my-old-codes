using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class DigitalProduct : Product//定义虚拟商品类 DigitalProduct继承Product   
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name">商品名称</param>
        /// <param name="price">商品价格</param>
        /// <param name="codeKey">虚拟商品密钥</param>
        public DigitalProduct(string name,decimal price ,string codeKey):base(name,price) {
        this.LicenseKey = codeKey;//添加有参数的构造函数，调用父类构造函数，在当前构造函数内给LicenseKey赋值
        }
        /// <summary>
        /// 定义string类的密钥后续用在构造函数中传输
        /// </summary>
        public string LicenseKey {  get; set; }//定义string类型的特有属性LicenseKey虚拟商品的密钥或密码
        /// <summary>
        /// 
        /// </summary>
        /// <returns>虚拟商品运费</returns>
        public override decimal CalculateShipping()
        {
            return 0;//虚拟商品不需要运费
        }
    }
}
