using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaSystem
{
    //电影类
    public  class Movie
    {
        public string Name { get; set; }      // 电影名称
        public string Director { get; set; }  // 导演
        public string Actor { get; set; }     // 主演
        public string Type { get; set; }      // 类型
        public string Story { get; set; }     // 剧情介绍
        public decimal Price { get; set; }    // 原价

        public Movie() { }

        public Movie(string name, string director, string actor, string type, string story, decimal price)
        {
            this.Name = name;
            this.Director = director;
            this.Actor = actor;
            this.Type = type;
            this.Story = story;
            this.Price = price;
        }
        }
}
