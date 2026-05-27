using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryModel
{
    public class CXB:IPopDrink
    {

        public void PopDrink()
        {
            System.Windows.Forms.MessageBox.Show("你选择了一瓶雪碧请取走");
        }
    }
}
