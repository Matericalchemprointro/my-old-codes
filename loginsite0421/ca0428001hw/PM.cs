using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ca0428001hw
{
    public  class PM
    {
        //用带参构造函数的方法先把internal改成public再加了一个static静态的
        


        public string mnID { get; set; }
        public string mnName { get; set; }
        public int mnAge { get; set; }
        public string mnGender { get; set; }

        public void SayHi()
        {
            Console.WriteLine($"大家好，我叫{mnName},年龄：{mnAge}，性别：{mnGender}");
        }

    }
}
