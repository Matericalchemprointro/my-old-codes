using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class Student
    {
        public Student (int id,string name,string sex ,DateTime borndate)
        {
            this.ID = id;
            this.Name = name;
            this.Sex = sex;
            this.BornDate = borndate;
        }
        
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Sex { get; set; } = string.Empty;
        public DateTime BornDate { get; set; }
    }
}
