using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace loginsite0421
{
    public class LoginInfo
    {
        List<LoginInfo>  list;
        new List<string> publicDataList = new List<string>();

        public string email{ get; set; }
        public string password{ get; set; }
        public string ID { get; set; }
        public string Name { get; set; }

        public void SetLoginInfo(string email, string password, string ID, string Name)
        {
            this.email = email;
            this.password = password;
            this.ID = ID;
            this.Name = Name;
        }




    }
}
