using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linq521CONSOLE
{
    public  class Fruit
    {
        public Fruit (string name, decimal price, string color, string taste, string addressID)
        {
            this.Name = name;
            this.Price = price;
            this.Color = color;
            this.Taste = taste;
            this.AddressID = addressID;
        }

        public string Name { get; set; }
        public decimal Price {  get; set; }
        public string Color {  get; set; }
        public string Taste {  get; set; }
        public string AddressID {  get; set; }
    }
}
