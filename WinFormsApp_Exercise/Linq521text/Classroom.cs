using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linq521text
{
    public class Classroom
    {

        public Classroom(int classroomId, string classroomName)
        { 
            this.ClassroomName = classroomName;
            this.ClassroomId = classroomId;
        
        }
        public int ClassroomId { get; set; }

        public string ClassroomName { get; set; }
    }
}
