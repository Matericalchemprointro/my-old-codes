using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ca0428001hw
{

    public static class Program
    {
        static void Main(string[] args)
        {
            Fun1();
            Console.ReadLine();
        }

        static void Fun1()
        {
            PM man = new PM() { mnAge = 20,mnGender="男",mnID="sexy001",mnName="jerry"};
            var ma = man.SayHi();
        }
    }
}
