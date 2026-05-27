using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ca0428002hw
{
    /// <summary>
    /// 检查套餐类，以后先做好页面设计再做好类
    /// </summary>
   public class healthyCheckItem
    {
        public healthyCheckItem() { }
        public healthyCheckItem(int id,List<healthyCheckItem>items) 
        {
            this.lists = items;

        
        
        
        }





        /// <summary>
        /// Amout is  mean count checkset item price
        /// </summary>
        public decimal Amount { get; set; }
        public List<healthyCheckItem> lists =  new List<healthyCheckItem>();


        public void GetAmout()
        {
            decimal amounts = 0;
            foreach (healthyCheckItem item in lists)
            {
                amounts +=item.
            }




        }
        //编号
        public string number { get; set; }





    }
}
