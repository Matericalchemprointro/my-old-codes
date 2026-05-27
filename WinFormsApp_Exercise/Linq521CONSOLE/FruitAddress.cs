using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linq521CONSOLE
{
    //水果的产地，编号要对上
    public class FruitAddress
    {
        public FruitAddress(string addressID, string city)
        {
            this.AddressID = addressID;
            this.AddressName = city;
        }

        public string AddressID { get; set; }
        public string AddressName { get; set; }
    }
}
