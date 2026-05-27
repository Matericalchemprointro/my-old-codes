using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace ConsoleApp2
{
    public class Program
    {
        static void Main(string[] args)
        {
            Fun2();
            Console.ReadLine();
        }

        /// <summary>
        /// 读取xml文档
        /// </summary>
        public static void ReadDataToXML()
        {
            //加载指定路径的xml文档
            XmlDocument docXML = new XmlDocument();
            //读出数据
            docXML.Load("myxml.xml");

            //获取xml文档对象的根节点
            XmlElement root = docXML.DocumentElement;
            //获取根节点name属性，并输出
            string root_name = root.GetAttribute("name");
            Console.WriteLine($"根节点name的值为{root_name}");
            //使用循环遍历这两个人
            // 1. 使用 XPath 选择根节点下的所有 "student" 子节点
            // "student" 表示直接子节点，"//student" 表示文档中任意位置的学生节点
            //也可以用root.childNodes,就是一个现成的集合

            //获取根节点的所有子节点集合
            foreach (XmlElement stuNode in root.ChildNodes)
            {
                //获取学号属性
                string stuNo = stuNode.GetAttribute("stuNo");
                Console.Write(stuNo + "    ");
                //遍历循环学生节点的所有子节点
                foreach (XmlElement item in stuNode.ChildNodes)
                {
                    Console.Write(item.InnerText + "   ");
                }
                Console.WriteLine();
            

            }



            /*XmlNodeList studentList = root.SelectNodes("student");（这是我自己的方法上面是老师教的）

            // 2. 检查是否找到了节点
            if (studentList != null)
            {
                Console.WriteLine("--- 开始遍历学生信息 ---");

                // 3. 使用 foreach 循环遍历每一个 student 节点
                foreach (XmlElement student in studentList)
                {
                    // --- 读取属性 (例如 stuNo) ---
                    // GetAttribute 如果找不到属性会返回空字符串，不会报错
                    string stuNo = student.GetAttribute("stuNo");

                    // --- 读取子节点的文本内容 (例如 Name, Age, Sex) ---
                    // 使用 SelectSingleNode 找到具体的子标签，然后取 InnerText
                    // 注意：这里假设你的子节点标签名分别是 name, age, sex (根据你图2的代码推断)
                    string name = student.SelectSingleNode("name")?.InnerText ?? "未知";
                    string age = student.SelectSingleNode("age")?.InnerText ?? "未知";
                    string sex = student.SelectSingleNode("sex")?.InnerText ?? "未知";

                    // --- 输出信息 ---
                    Console.WriteLine($"学号: {stuNo}, 姓名: {name}, 年龄: {age}, 性别: {sex}");}}*/
                
            
        }

        /// <summary>
        /// 写入xml文档
        /// </summary>
        public static void WriteDataToXML()
        {
            //使用代码创建xml文档
            XmlDocument xmlDoc = new XmlDocument();
            //创建版本信息
            XmlDeclaration version =xmlDoc.CreateXmlDeclaration("1.0","utf-8",null);
            //add your vision imformation to xml doc 
            xmlDoc.AppendChild(version);
            //创建根节点文件夹
            XmlElement root =   xmlDoc.CreateElement("people");
            //给root节点添加name属性值为Jennie
            root.SetAttribute("name", "Jennie");
            //create a student element ,after add in to root element
            XmlElement stu1 = xmlDoc.CreateElement("student");
            //set a student number attribute and add new guy ..
            stu1.SetAttributeNode("stuNo", "1010");
            //create others element and add to stu1 element
            XmlElement nameNode = xmlDoc.CreateElement("name");
            //给节点添加文本值，也就是写尖括号中间的文本
            nameNode.InnerText = "A";
            XmlElement sexNode = xmlDoc.CreateElement("sex");
            sexNode.InnerText = "male";
            XmlElement ageNode = xmlDoc.CreateElement("age");
            ageNode.InnerText = "18";
            // add your attribute to your stu1element
            stu1.AppendChild(nameNode);
            stu1.AppendChild(ageNode);
            stu1.AppendChild(sexNode);
            //add your stu1 to root element
            root.AppendChild(stu1);
            //finally,add your root element into xml doc ,and save this xmldoc in /bin/debug/Table of Contents

            //add to root and xml only need one times
            /*xmlDoc.AppendChild(root);
            xmlDoc.Save("myxml.xml");//the filename and its format*/

            //create others element and add to stu2 element,but here is stu2
            //dont need create a attribute (such as name sex age )anymore
            XmlElement stu2 = xmlDoc.CreateElement("student");
            //set a student number attribute and add new guy ..
            stu2.SetAttributeNode("stuNo", "1011");
            nameNode.InnerText = "B";
            sexNode.InnerText = "Female";
            ageNode.InnerText = "19";
            // add your attribute to your stu1element
            stu2.AppendChild(nameNode);
            stu2.AppendChild(ageNode);
            stu2.AppendChild(sexNode);
            //add your stu1 to root element
            root.AppendChild(stu2);
            //finally,add your root element into xml doc ,and save this xmldoc in /bin/debug/Table of Contents
            xmlDoc.AppendChild(root);
            xmlDoc.Save("myxml.xml");//the filename and its format
            //../../is up two flo add before myxml also in"here''






            //将根节点添加到xml文档中
            xmlDoc.AppendChild(root);
            //save your xml doc to project bin in debug
            xmlDoc.Save("myXml.xml");
        }



        static void Fun2()
        {
            Console.WriteLine();
            //获取输入选择的结果
            int result = int.Parse(Console.ReadLine());
            switch (result) { 
            case 0: Console.WriteLine(); WriteDataToXML();    break;
                    case 1: Console.WriteLine();ReadDataToXML(); break;
                    default: return;

            
            }
        
        }

        [CustomAttribute]//这玩意可以放在类的上面也就是修饰类，也可以修饰字段，修饰属性，修饰方法都是可以的

        static void Fun1()
        {
            Console.WriteLine("===== 接口+泛型工厂练习 =====");

            // 1. 用泛型工厂创建台式机
            Desktop legionTower = ComputerFactory.CreateComputer<Desktop>("联想", "Legion_Tower", 5000);
            legionTower.PrintInfo(); // 输出题目要求的信息
            legionTower.LeftClick();
            legionTower.RightClick();

            Console.WriteLine("\n-------------------------\n");

            // 2. 用泛型工厂创建笔记本
            Laptop thinkPad = ComputerFactory.CreateComputer<Laptop>("联想", "ThinkPad_X1", 8999);
            thinkPad.LeftClick();
            thinkPad.RightClick();
            thinkPad.Type("Hello, 我正在用笔记本打字！");

            Console.ReadLine();
        }







    }

        
        
     }  
    
    