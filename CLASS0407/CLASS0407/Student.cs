using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLASS0407
{
    internal class Student
    {
        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 年龄
        /// </summary>
        public int Age { get; set; }
        /// <summary>
        /// 证件号码
        /// </summary>
        public int IDnumber { get; set; }
        /// <summary>
        /// Displays the person's name, age, and identification number to the console.
        /// </summary>
        public void ShowInfo()
        {
            Console.WriteLine("姓名：{0}，年龄：{1}，证件号码：{2}",this.Name,this.Age,this.IDnumber);
        }
        /// <summary>
        /// Displays a greeting message that includes the person's name, age, and student ID number.
        /// </summary>
        public void saidHello()
        {
            Console.WriteLine($"大家好，我是{this.Name}，今年{this.Age}岁了，我的学号是{this.IDnumber}");
        }
    }
}
