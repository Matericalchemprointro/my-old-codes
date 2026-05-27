using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CH07Demo01
{
    
        /*Description<> dci = new Dictionary<string, string>();*/

        public class Job
        {
            // 工作项名称
            public string Name { get; set; }
            // 工作项描述
            public string Description { get; set; }

            // 构造函数
            public Job(string name, string description)
            {
                Name = name;
                Description = description;
            
        }
    }
}
