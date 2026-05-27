using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLASS0407
{
    internal class telePhone
    {
        /// <summary>
        /// 定义一个手机类，包含以下特征：品牌、颜色、价格和一个显示手机信息的方法。然后创建手机对象测试一下
        /// </summary>
        public  string phoneBrand { get; set; }
        public  string phoneColor { get; set; }
        public  double phonePrice {  get; set; }
        public void phoneIntro()
        {
            Console.WriteLine($"这个手机是{this.phoneBrand},颜色为{this.phoneColor},一共{this.phonePrice}美元");
        }
    }
}
