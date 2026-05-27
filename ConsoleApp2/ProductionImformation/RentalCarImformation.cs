using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionImformation
{

    /// <summary>
    /// 汽车信息类
    /// </summary>
    [Serializable]//老版本如果没有这个可能会报错允许类被序列化。
    public abstract class RentalCarImformation
    {
        public RentalCarImformation() { }


        public RentalCarImformation(string name,string color ,double dailyrent,string licenseno,int rentdata,int rated,int yearofservice,string username) {
            this.Color = color;
            this.Name = name;
            this.DailyRent = dailyrent;
            this.LicenseNo = licenseno;
            this.RentData = rentdata;
            this.Rated= rated;
            this.YearsOfservice = yearofservice;
            this.RentUser = username;
        
        }


        /// <summary>
        /// 汽车颜色
        /// </summary>
        public string Color { get; set;  }
        /// <summary>
        /// 日租金
        /// </summary>
        public double DailyRent {  get; set; }
        /// <summary>
        /// 车牌号码
        /// </summary>
        public string LicenseNo {  get; set; }
        /// <summary>
        /// 汽车名称
        /// </summary>
        public string Name {  get; set; }
        /// <summary>
        /// 使用时间
        /// </summary>
        public int RentData {  get; set; }
        /// <summary>
        /// 租用者
        /// </summary>
        public string RentUser {  get; set; }
        /// <summary>
        /// 服务年限
        /// </summary>
        public int YearsOfservice {  get; set; }
        /// <summary>
        /// 核定载重
        /// </summary>
        public int Rated {  get; set; }

        //一个可以重写的at方法
        public abstract decimal Vehicle();
    }
}
