using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CH07Demo
{
    public  class people
    {
        //这里是直接就public赋值老是记不住
        //也可以在父类这里搞一个构造函数，然后在子类的构造函数的小括号填完之后，冒号一个base：（id,name,sex,age）
        //这叫使用base关键字调用父类构造函数，使用this关键字是用来调用当前类的构造函数，这是用来对比记忆的逻辑
        
        public people() { }
        public people(int id,string name ,int age , string gender) 
        { 
            this.Name = name;
            this.Gender= gender;
            this.Age= age;
            this.Id = id;

        }
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
    }
}
