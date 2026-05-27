using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CH08HW
{
    public class Operation
    {
        public int NumberA; public int NumberB; public int NumberC;

        public Operation() { }

        public Operation(int num1,int num2,int num3)
        { 
        this.NumberA = num1;
            this.NumberB = num2;
            this.NumberC = num3;
        }

        //父类的虚方法
        public virtual double GetResult()
        {
            GetResult = NumberA+NumberB;
        }



    }



}
