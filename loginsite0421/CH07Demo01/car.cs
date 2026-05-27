using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CH07Demo01
{
    public class car
    {
        public int id { get; set; }

        public string address { get; set; }
        public car() { }
        public car(int id,string address) {
            this.address = address;
            this.id = id;
        }

        public void output(int id, string address)
        {
            Console.WriteLine($"型号为{id}、产地为{address}的汽车在行驶");
        }
    }
}
