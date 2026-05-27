using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLASS0407
{
    internal class schoolMannger
    {
        //学校管理系统类，包含学生和教师的列表，以及相关的方法来管理学生和教师的信息。
        private List<Student> studentList = new List<Student>();    //创建一个学生列表来存储学生对象
        private List<Teacher> teacherList = new List<Teacher>();    //创建一个教师列表来存储教师对象

        //方法来添加学生信息
        public void AddStudent(string name, int age, string grade)
        {
            Student student = new Student { Name = name, Age = age, };    //创建一个新的学生对象并设置属性
            studentList.Add(student);    //将学生对象添加到学生列表中
        }

        public class Teacher//教师类,嵌套式的老师类
        {
            public string Name { get; set; }    //教师姓名属性
            public int Age { get; set; }        //教师年龄属性
            public string Subject { get; set; } //教师教授的科目属性
        }
        // 4. 展示所有学生信息
        public void showAllStudents()
        {
            Console.WriteLine("学生信息列表：");
            foreach (var student in studentList)
            {
                Console.WriteLine($"姓名: {student.Name}, 年龄: {student.Age}");
            }

            //以对象的形式比较学生的年龄，使用for循环遍历学生列表的每个学生对象，并比较年龄属性，输出年龄最大的学生信息
            Student maxStudent = null;

            for (int i = 0; i < studentList.Count; i++)
            {
                if (maxStudent == null || studentList[i].Age > maxStudent.Age)//如果当前学生对象的年龄大于最大学生对象的年龄
                {
                    maxStudent = studentList[i];//将当前学生对象赋值给最大学生对象
                }

            }

            if (maxStudent != null)
            {
                Console.WriteLine($"年龄最大的学生是: 姓名: {maxStudent.Name}, 年龄: {maxStudent.Age}");
            }

                /*studentList[i ];//获取当前学生对象

            if (maxStudent == null || stuTemp.Age > maxStudent.Age)//如果当前学生对象的年龄大于最大学生对象的年龄
            {
                maxStudent = studentList[i] ;//将当前学生对象赋值给最大学生对象
            }

        }*/

                /*studentList.Sort((s1, s2) => s2.Age.CompareTo(s1.Age));    //按照年龄降序排序学生列表
                if (studentList.Count > 0)
                {
                    var oldestStudent = studentList[0];
                    Console.WriteLine($"年龄最大的学生是: 姓名: {oldestStudent.Name}, 年龄: {oldestStudent.Age}");
                } */
            }
    }
}
