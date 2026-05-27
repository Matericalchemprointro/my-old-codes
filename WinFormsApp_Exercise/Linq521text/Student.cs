using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linq521text
{
    public  class Student
    {
        public Student (int classroomid, string name,int age,string sex)
        {
            this.ClassroomId = classroomid;
            this.Name = name;
            this.Age = age;
            this.Sex = sex;
        }

        public int ClassroomId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Sex { get; set; }
    }
}
