using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace loginsite0421
{
    public partial class PublicData : Component
    {
        public static List<LoginInfo> publicDataList = new List<LoginInfo>();
        public PublicData()
        {
            InitializeComponent();
        }

        

        public PublicData(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }
    }
}
