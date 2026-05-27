using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace CinemaSystem
{
    //读取文件工具类
    public static class XmlHelper
    {
        // 解析XML并返回场次列表
        public static List<ScheduleItem> LoadSchedule(string filePath)
        {
            List<ScheduleItem> list = new List<ScheduleItem>();
            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);
            XmlNodeList nodes = doc.SelectNodes("/Schedule/MovieItem");

            foreach (XmlNode node in nodes)
            {
                // 1. 创建电影对象
                Movie movie = new Movie(
                    node["Name"].InnerText,
                    node["Director"].InnerText,
                    node["Actor"].InnerText,
                    node["Type"].InnerText,
                    node["Story"].InnerText,
                    Convert.ToDecimal(node["Price"].InnerText)
                );

                // 2. 创建场次对象
                ScheduleItem item = new ScheduleItem();
                item.Movie = movie;
                item.Time = node["Time"].InnerText;

                list.Add(item);
            }
            return list;
        }
    }
}
