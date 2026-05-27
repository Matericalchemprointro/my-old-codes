using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryModel
{
    /// <summary>
    /// 红茶
    /// </summary>
    public  class CHC:IPopDrink
    {
        public void PopDrink()
        {
            System.Windows.Forms.MessageBox.Show("你选择了一瓶红茶请取走");
        }
    }
}
