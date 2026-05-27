using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryModel
{
    /// <summary>
    /// 酸奶类
    /// </summary>
    public class CSN: IPopDrink
    {
        public void PopDrink()
        {
            System.Windows.Forms.MessageBox.Show("你选择了一瓶酸奶请取走");
        }
    }
}
