using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace ConsoleApp2
{
    [XmlRoot("this is the palyerdata")]
    public class PlayerInfo
    {
        //these attribute will change to like this class teach<name>...</name> the format!
        public string Name { get; set; }
        
        public int level { get; set; }
        public float HP { get; set; }

        // if you want have a唯一 标签 like teacher do,can write id here 
        [XmlAttribute("PlayerUsername")]
        public string playerusername { get; set; }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="player">序列化保存用户信息</param>
        public void savePlayer(PlayerInfo player)
        {
            //创建一个序列化器，专门处理PlayerInfo类型
            XmlSerializer serializer = new XmlSerializer(typeof(PlayerInfo));

            //直接写入文件，他会自动把对象转化成漂亮的xml格式
            using(FileStream fs = new FileStream("save.xml",FileMode.Create))
            {
                serializer.Serialize(fs, player);
            }
        }
    }


    
}
