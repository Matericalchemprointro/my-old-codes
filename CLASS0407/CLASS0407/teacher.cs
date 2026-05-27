using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLASS0407
{
    internal class teacher
    {
        /// <summary>
        /// 定义老师的类，包含以下特征：姓名、年龄、职称和一个显示老师信息的方法。然后创建老师对象测试一下
        /// 
        public string Name { get; set; }
        public string Description { get; set; } 

        public int Age { get; set; } = 0;

        /// <summary>
        /// 学生数组
        /// 
        private Student[] students = new Student[3];//私有字段，存储学生对象的数组，长度为3
        


        private int studentCount = 0;//私有字段，记录当前学生数量

        /// 添加学生的方法
        /// 
        public bool AddStudent(Student student)
        {
            if (studentCount < students.Length)
            {
                students[studentCount] = student;
                studentCount++;
                return true; // 添加成功
            }
            else
            {
                Console.WriteLine("无法添加学生，已达到最大容量。");
                return false; // 添加失败
            }
        }




        /*public void AddStudent(Student student)
        {
            if (studentCount < students.Length)
            {
                students[studentCount] = student;
                studentCount++;
            }
            else
            {
                Console.WriteLine("无法添加学生，已达到最大容量。");
            }
        }*/
    }
}
