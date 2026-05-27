using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JerrysHomeWork0426
{
    public class DataManager
    {
        // 员工集合，用BindingList方便绑定DataGridView
        public BindingList<Employee> Employees { get; set; }
        // 考勤记录字典，key是【工号+日期】，保证每天只能签一次到
        public Dictionary<string, AttendanceRecord> AttendanceRecords { get; set; }

        public DataManager()
        {
            Employees = new BindingList<Employee>();
            AttendanceRecords = new Dictionary<string, AttendanceRecord>();
        }

        // 新增员工（判断工号唯一）
        public bool AddEmployee(Employee emp)
        {
            if (Employees.Any(e => e.Id == emp.Id))
                return false; // 工号重复，添加失败
            Employees.Add(emp);
            return true;
        }

        // 删除员工
        public void DeleteEmployee(Employee emp)
        {
            Employees.Remove(emp);
        }

        // 模糊查询员工（按工号）
        public List<Employee> QueryEmployees(string keyword)
        {
            return Employees.Where(e => e.Id.Contains(keyword)).ToList();
        }

        // 签到
        public bool SignIn(string empId, string empName)
        {
            string key = $"{empId}_{DateTime.Now:yyyy-MM-dd}";
            if (AttendanceRecords.ContainsKey(key))
                return false; // 今天已经签到过了

            AttendanceRecords.Add(key, new AttendanceRecord
            {
                EmployeeId = empId,
                EmployeeName = empName,
                SignInTime = DateTime.Now
            });
            return true;
        }

        // 签退
        public bool SignOut(string empId)
        {
            string key = $"{empId}_{DateTime.Now:yyyy-MM-dd}";
            if (!AttendanceRecords.ContainsKey(key))
                return false; // 还没签到，不能签退

            AttendanceRecords[key].SignOutTime = DateTime.Now;
            return true;
        }
    }
}
