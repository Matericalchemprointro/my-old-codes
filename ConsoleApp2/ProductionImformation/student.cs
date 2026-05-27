using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.Design;
using System.Runtime.CompilerServices;

namespace ProductionImformation
{
    /// <summary>
    /// 学生类
    /// </summary>
    [Serializable]//老版本如果没有这个可能会报错允许类被序列化。
    public class student
    {
        public student() {  }
        public student(string id,string name, int age ) 
        {
            this.ID = id;
            this.Name = name;
            this.Age = age;
        }

       
        public string ID {  get; set; }
        public string Name {  get; set; }
        public int Age {  get; set; }
    }
}
