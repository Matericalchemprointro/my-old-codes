using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork0427
{
  public class Employee
    {
        /// <summary>
        /// 工号
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }

        public int Age { get; set;  }

        public string Gender { get; set; }

        /// <summary>
        /// 每个类里面都默认有一个无参构造函数
        /// </summary>
        public  Employee ()
        {
            return;
        }

        public Employee (string ID,string emeName,string sex,int
            eAge){
            this.Name = emeName;
            this.Age = eAge;
            this.Gender = sex;
            this.Id = ID;
        
        
        }


    }
}
