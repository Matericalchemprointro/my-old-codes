using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JerrysHomeWork0426
{
    /// <summary>
    /// 新建一个类用来装考勤记录
    /// </summary>
    public class AttendanceRecord
    {
        //
        public AttendanceRecord() { }
        //员工号
       public string EmployeeId { get; set; }
        //员工名字
        public string EmployeeName { get; set; }
        /// <summary>
        /// 签退时间
        /// </summary>
        public DateTime SignInTime { get; set; }
        /// <summary>
        /// 可以为空，复习上一章内容可空类型
        /// </summary>
        public DateTime? SignOutTime { get; set; } 
    }
}
