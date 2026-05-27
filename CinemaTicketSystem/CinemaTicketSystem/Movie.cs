using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTicketSystem
{
    /// <summary>
    /// 电影类
    /// </summary>
    public class Movie
    {
        public Movie()
        {

        }

        public Movie (string moviename , string director , string actor , string movietype ,decimal price)
        {
            this.MovieName = moviename;
            this.Director = director;
            this.Price = price;
            this.Actor= actor;
            this.MovieType= movietype;
        }
        public string MovieName { get; set; }
        public string Director { get; set; }
        public string Actor { get; set; }
        public string MovieType { get; set; }
        public  decimal Price { get; set; }

        public string 海报路径 { get; set; }

        // 一场电影有很多场次
        public List<ScheduleItem> ListSche{ get; set; }

        public void Movies()
        {
            ListSche = new List<ScheduleItem>();
            return;
        }
    }
    
}
