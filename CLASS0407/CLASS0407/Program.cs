using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLASS0407
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 封装一个学生类，包含姓名、年龄、学号等属性，以及一个方法来显示学生信息和一个方法来打招呼。
            /*//1.创建一个学生对象，给对象的属性赋值，并调用方法显示学生信息和打招呼。
            //实例化对象
            Student student1 = new Student();
            //2.初始化对象
            student1.Name = "张三";
            student1.Age = 20;
            student1.IDnumber = 1001;
            //3.调用方法
            student1.ShowInfo();
            student1.saidHello();
            //1.创建一个手机对象
            telePhone phone1 = new telePhone();
            //初始化对象
            phone1.phoneBrand = "oppo";
            phone1.phoneColor = "粉金色";
            phone1.phonePrice = 6999;
            //3.调用方法
            phone1.phoneIntro();*/

            /* //虽然封装了还是需要先实例化
             @operator op = new @operator();//实例化对象
             op.fun1();//调用封装好的方法*/

            /*//调用封装好的有参数方法
            @operator op = new @operator();
            op.fun2(10);//在空格里输入行数，输出对应行数的*号*/

            /* @operator op = new @operator();
             int result = op.fun4(10, 20);//调用封装好的有返回值方法
             Console.WriteLine($"你输入的两个数的和是：{result}");*/

            /*@operator op = new @operator();//实例化对象
            int result = op.fun8();//调用封装好的有返回值方法，生成一个1-100的随机数
            Console.WriteLine($"生成的随机数是：{result}"); //按了那个按钮不去接水也不会影响机器正常运行，说明封装了方法之后，外界对方法的调用不受内部实现细节的影响，增强了代码的安全性和稳定性。
*/
            /*teacher tea1 = new teacher();//实例化对象
            tea1.Name = "李老师"; //初始化对象
            tea1.Description = "数学老师";//
            tea1.Age = 35;

            Student stu1 = new Student();
            stu1.Name = "Lisa";
            stu1.Age = 2;
            stu1.IDnumber = 1001;

            Student stu2 = new Student();
            stu2.Name = "Tom";
            stu2.Age = 3;
            stu2.IDnumber = 1002;

            Student stu3 = new Student();
            stu3.Name = "Alice";
            stu3.Age = 4;
            stu3.IDnumber = 1003;

            //调用封装好的方法，给老师添加学生
            //tea1.AddStudent(stu1);
            bool result1 = tea1.AddStudent(stu1);
            Console.WriteLine("新增学生：" + (result1 ? "成功" : "失败"));
            bool result2 = tea1.AddStudent(stu2);
            Console.WriteLine("新增学生：" + (result2 ? "成功" : "失败"));
            bool result3 = tea1.AddStudent(stu3);
            Console.WriteLine("新增学生：" + (result3 ? "成功" : "失败"));*/
            #endregion
            #region 封装一个学校管理系统，包含学生和教师的管理功能。要求能够任意添加学生和教师的信息，并且能够显示所有学生和教师的信息。
            /*schoolMannger mannger = new schoolMannger();
            mannger.AddStudent("张三", 20, "大一");
            mannger.showAllStudents();
            mannger.AddStudent("李四", 21, "大二");
            mannger.showAllStudents();
            mannger.AddStudent("王五", 22, "大三");
            mannger.showAllStudents();
            mannger.AddStudent("赵六", 23, "大四");
            mannger.showAllStudents();
            mannger.AddStudent("田七", 24, "研究生");
            mannger.showAllStudents();
            mannger.AddStudent("钱八", 25, "博士生");
            mannger.showAllStudents();*/

            /*schoolMannger op = new schoolMannger();//实例化对象
             op.showAllStudents();//调用封装好的方法，显示所有学生信息*/


            //Console.WriteLine($"年龄最大的学生是: 姓名: {oldestStudent.Name}, 年龄: {oldestStudent.Age}");
            #endregion
            #region 使用foreach循环遍历字符串、字符数组和整数数组，并输出每个元素。
            /*string word = "我是一个字符串";//定义一个字符串变量
            foreach (var c in word) { //使用foreach循环遍历字符串中的每个字符
                Console.WriteLine(c); //输出当前字符
            }
            Console.WriteLine("-----------------------");
            char [] chars = { 'a', 'b', 'c', };//定义一个字符数组
            char[] chars2 = word.ToCharArray();//将字符串转换为字符数组
            foreach (var c in chars2) { //使用foreach循环遍历字符数组中的每个字符
                Console.WriteLine(c); //输出当前字符
            } Console.WriteLine("-----------------------");
            int[] numbers = { 1, 2, 3, 4, 5 };//定义一个整数数组
            foreach (var n in numbers) { //使用foreach循环遍历整数数组中的每个元素
                Console.WriteLine(n); //输出当前元素
            } Console.WriteLine("-----------------------");

            //var 定义的变量会根据赋值的类型自动推断出变量的类型，简化了代码的书写，提高了代码的可读性和维护性。
             var chars3 = word.ToCharArray();//使用var定义一个变量来存储字符串转换为字符数组的结果
            int num1 = 0;//使用int定义一个整数变量来存储一个数值
            var num2 = 1;//使用var定义一个变量来存储一个数值，编译器会根据赋值的类型自动推断出变量的类型为int
             Console.WriteLine($"num1的值是：{num1}，num2的值是：{num2}"); //输出num1和num2的值
             Console.WriteLine($"chars3的类型是：{chars3.GetType()}"); //输出chars3的类型,
            Console.WriteLine($"num2的类型是：{num2.GetType()}"); //输出num2的类型
            //GetType()方法是Object类中的一个方法，用于获取对象的类型信息，返回一个Type对象，包含了对象的类型名称、命名空间、程序集等信息。
            Console.WriteLine("获取第一个数字的类型"+num1.GetType()); //输出num1的类型
             Console.WriteLine("获取第二个数字的类型"+num2.GetType()); //输出num2的类型
             Console.WriteLine("获取第一个字的类型"+chars3.GetType()); //输出chars3的类型*/


            #endregion
            #region 字符串的常用的方法
            /* string str1 = "Hello, World!";
             string str2 = "Hello, World!";
             //比较字符串是否相等
             //comparee方法比较两个字符串的大小，返回一个整数值也就是ASSCI码，
             //表示比较结果，如果返回0表示两个字符串相等，如果返回负数表示第一个
             //字符串小于第二个字符串，如果返回正数表示第一个字符串大于第二个字符串。
             //Console.WriteLine("比较字符串是否相等：" + str1.CompareTo(str2)); //输出0，表示两个字符串相等
             //使用string.Concat方法连接两个字符串，输出结果为"Hello, World!Hello, World!"
             Console.WriteLine("比较字符串是否相等："+string.Concat(str1, str2));
             //输出True，表示两个字符串相等
             //方法重载了Equals方法，比较两个字符串的内容是否相等，返回一个布尔值，如果返回True表示两个字符串相等，如果返回False表示两个字符串不相等。
             Console.WriteLine( "比较字符串是否相等：" + str1.Equals(str2));
             //使用string.Concat方法连接三个字符串，输出结果为"Hello, World! Hello, World!"
             Console.WriteLine("连接字符串：" + string.Concat(str1, " ", str2));
             Console.WriteLine("连接之后的字符串"+ string.Concat(str1, " ", str2), "你好世界");
             //验证是否包含某个指定子字符串，输出结果为True
             Console.WriteLine("验证是否包含某个指定子字符串：" + str1.Contains("World"));
             //使用string.Format方法格式化字符串，输出结果为"Hello, World! Hello, World!"
             Console.WriteLine(string.Format("格式化字符串：{0} {1}", str1, str2));
             //验证是否以某个指定子字符串开头，输出结果为True
             Console.WriteLine("验证是否以某个指定子字符串开头：" + str1.StartsWith("Hello"));
             //验证是否以某个指定子字符串结尾，输出结果为True
             Console.WriteLine("验证是否以某个指定子字符串结尾：" + str1.EndsWith("World"));
             //使用string.Join方法将一个字符串数组连接成一个字符串
             Console.WriteLine(string.Join(" ", str1, str2));
             //删除字符串首部的空白字符
             Console.WriteLine(str1.TrimStart());
             //删除字符串尾部的空白字符
             Console.WriteLine(str1.TrimEnd());//不是string类的方法，是string实例的方法
             //删除字符串首尾的空白字符
             Console.WriteLine(str1.Trim());
             //将字符串中的字母转换为大写形式
             Console.WriteLine(str1.ToUpper());
             //将字符串中的字母转换为小写形式
             Console.WriteLine(str1.ToLower());
             //使用string.Replace方法替换字符串中的指定子字符串，输出结果为"Hi, World!"
             Console.WriteLine(str1.Replace("Hello", "Hi"));
             //使用string.Substring方法提取字符串中的子字符串，输出结果为"World"
             Console.WriteLine(str1.Substring(7, 5));
             //用-分隔字符串，并返回一个字符串数组，输出结果为["Hello", "World!"]
             string[] strArray = str1.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
             string[] strArray2 = str1.Split(new char[] { '_' }, StringSplitOptions.RemoveEmptyEntries);
             string[] newword = str1.Split('~');
             //查找字符串中第一次出现某个指定子字符串的位置，输出结果为7，没找到返回-1
             Console.WriteLine(str1.IndexOf("World"));
             //尾次出现某个指定子字符串的位置，输出结果为7，没找到返回-1
             Console.WriteLine(str1.LastIndexOf("World"));
             //将新字符串插入到指定位置，输出结果为"Hello, World! Hi"
             Console.WriteLine(str1.Insert(13, " Hi"));
             //使用string.IsNullOrEmpty方法判断字符串是否为null或空字符串，输出结果为False
             Console.WriteLine(string.IsNullOrEmpty(str1));
             //使用string.IsNullOrWhiteSpace方法判断字符串是否为null、空字符串或仅包含空白字符，输出结果为False
             Console.WriteLine(string.IsNullOrWhiteSpace(str2));
             //使用Normalized方法判断字符串是否为规范化形式，输出结果为True
             Console.WriteLine(str1.IsNormalized());
             //使用string.PadLeft方法在字符串左侧填充指定字符，使字符串达到指定长度，输出结果为"     Hello, World!"
             Console.WriteLine(str1.PadLeft(str1.Length + 5, ' '));
             //使用string.PadRight方法在字符串右侧填充指定字符，使字符串达到指定长度，输出结果为"Hello, World!     "
             Console.WriteLine(str1.PadRight(str1.Length + 5, ' '));*/
            //AppendLine方法是Console类中的一个方法，用于在控制台输出一行文本，并在文本末尾添加一个换行符，使下一次输出从新的一行开始。
            /* StringBuilder sb = new StringBuilder("Hello, World!");
             sb.AppendLine("Hello, World!"); //在控制台输出"Hello, World!"并换行
             sb.AppendLine("Welcome to C# programming!"); //在控制台输出"Welcome to C# programming!"并换行
             sb.AppendLine("Have a nice day!"); //在控制台输出"Have a nice day!"并换行
             Console.WriteLine("这是使用AppendLine方法输出的文本。"); //在控制台输出"这是使用AppendLine方法输出的文本。"
             Console.WriteLine("这是使用WriteLine方法输出的文本。"); //在控制台输出"这是使用WriteLine方法输出的文本。"
             Console.WriteLine("这是使用Write方法输出的文本。"); //在控制台输出"这是使用Write方法输出的文本。"，但不会换行
             Console.WriteLine("这是继续使用Write方法输出的文本。"); //在控制台继续输出"这是继续使用Write方法输出的文本。"，但不会换行
             Console.WriteLine(); //在控制台输出一个空行，使下一次输出从新的一行开始
             Console.WriteLine("这是使用WriteLine方法输出的文本。"); //在控制台输出"这是使用WriteLine方法输出的文本。"，并换行*/











            #endregion
            #region 第十五章课后作业
            ///作业一:.有一个姓名数组已经存储了10个姓名，请完成以下功能
            ///(1)查找姓”李”的人数量
            ///(2)查找姓名中包含”杰”的人的数量
            ///(3)查找姓名为三个及以上字数的人的数量
            ///(4)将所有姓名中的”俊”替换为”帅”
            ///(5)将所有姓名以”–”连接为一个新字符串后再输出
            //先给学生数组添加十个名字
            string[] students = new string[10] { "Alice", "Bob", "Charlie", "David", "Eve", "Frank", "Grace", "Hannah", "Ivy", "Jack" };
            //查找名字中有字母a的学生，并输出他们的名字
            int countA = 0; //统计姓A的人数量
            foreach (string student in students)
            {
                if (student.Contains("a") || student.Contains("A"))
                {
                    Console.WriteLine(student);
                    countA++;
                }
            }
            //计算名字中有字母a的学生的数量，并输出结果
            Console.WriteLine("名字中有字母a的学生数量为: " + countA);
            //查找姓名中包含”e”的人的数量
            int countE = 0; //统计姓名中包含”e”的人数
            foreach (string student in students)
            {
                if (student.Contains("e") || student.Contains("E"))
                {
                    countE++;
                }
            }
            Console.WriteLine("姓名中包含”e”的人数为: " + countE);
            //查找姓名为三个字母的人
                         int countThreeWords = 0; //统计姓名为三个字母的人数
                        foreach (string student in students)
                        {
                            if (student.Length >= 3)
                            {
                                countThreeWords++;
                            }
            }
            Console.WriteLine("姓名为三个字母的人数为: " + countThreeWords);
            //将所有姓名中的”a或者A”替换为”M”
            for (int i = 0; i < students.Length; i++)
            {
                students[i] = students[i].Replace("a", "M").Replace("A", "M");
            }
            Console.WriteLine("将所有姓名中的”a或者A”替换为”M”后的结果为: " + string.Join(", ", students));
            //将所有姓名以”–”连接为一个新字符串后再输出
            string result = string.Join("-", students); //设置连接符为"-"
            Console.WriteLine("将所有姓名以”–”连接为一个新字符串后的结果为: " + result);

            //作业二：.请输入一个姓名，然后截取其中”名”部分输出
            string name = "张三丰"; //定义一个姓名字符串
            string lastName = name.Substring(1); //使用Substring方法截取姓名中的名字部分，假设lastname为一个字
            Console.WriteLine("姓名中的名字部分是: " + lastName); //输出截取的名字部分

            //作业三：请输入一个姓名,然后查找是否包含”志”,如果包含则输出其位置
            string inputName = "刘志庚"; //定义一个输入的姓名字符串，不写这个后面就无法编译通过，因为inputName变量在后面被使用了，但是没有被定义和初始化，所以需要先定义一个输入的姓名字符串，才能在后面使用这个变量来查找是否包含”志”以及输出其位置。
            //用户输入姓名
            Console.WriteLine("请输入一个姓名：");
            inputName = Console.ReadLine();//读取用户输入的姓名
            int index = inputName.IndexOf("志");
            if (index != -1)
            {
                Console.WriteLine("姓名中包含”志”，其位置为: " + (index+1));
            }
            else
            {
                Console.WriteLine("姓名中不包含”志”");
            }

            //作业四：请输入一个姓名，然后在其最前方插入”广创”,再输出。
            string inputName2 = "王小明"; //定义一个输入的姓名字符串
            Console.WriteLine("请输入一个需要前面添加一个广创的姓名：");
            inputName2 = Console.ReadLine();//读取用户输入的姓名
            //用stringBuiler的Insert方法在输入的姓名最前方插入”广创” 
            StringBuilder sb = new StringBuilder(inputName2); //创建一个StringBuilder对象，并将输入的姓名作为参数传入构造函数
            sb.Insert(0, "广创"); //在StringBuilder对象的最前方插入”广创”，参数0表示插入位置为字符串的开头
            Console.WriteLine("插入后的姓名为: " + sb.ToString());

            //作业五：请输入某人的英文名，然后转换为大写再输出。
            string engName = "jerry"; //定义一个输入的英文名字符串
            Console.WriteLine("请输入一个需要全部转成大写字母的英文名：");
            engName = Console.ReadLine();//读取用户输入的英文名
            string changedEngName = engName.ToUpper(); //将英文名转换为大写
            Console.WriteLine("转换为大写后的英文名为: " + changedEngName);

            //作业六：请输入某人的姓名、性别、年龄，然后拼接起来再输出。
            string personName = "张三"; //定义一个输入的姓名字符串
            char sex = '男'; //定义一个输入的性别字符
            int age = 25; //定义一个输入的年龄整数
            Console.WriteLine("请输入需要姓名年龄性别拼接的个人信息：");
            Console.WriteLine("请输入姓名：");
            personName = Console.ReadLine();//读取用户输入的姓名
            Console.WriteLine("请输入性别：");
            sex = Console.ReadLine()[0];//读取用户输入的性别
            Console.WriteLine("请输入年龄：");
            age = int.Parse(Console.ReadLine());//读取用户输入的年龄
            StringBuilder sb2 = new StringBuilder(); //创建一个StringBuilder对象
            sb2.Append("姓名: ").Append(personName).Append(", 性别: ").Append(sex).Append(", 年龄: ").Append(age);
            Console.WriteLine("拼接后的信息为: " + sb2.ToString());

            //作业七：请输入一个姓名，然后转换成字符数组再输出。
            Console.WriteLine("请输入一个需要转换成字符数组的姓名：");
            string inputName3 = Console.ReadLine(); //读取用户输入的姓名
            char[] nameArray = inputName3.ToCharArray(); //将姓名转换为字符数组
            Console.WriteLine("转换为字符数组后的结果为: " + string.Join(", ", nameArray));

            //作业八  : 请输入一个(英文)姓名，然后判断其长度是奇数还是偶数。
            Console.WriteLine("请输入一个需要判断长度是奇数还是偶数的英文姓名：");
            string inputName4 = Console.ReadLine(); //读取用户输入的英文姓名
                        int length = inputName4.Length; //获取姓名的长度
                        if (length % 2 == 0)
            {   //判断长度是否为偶数
                Console.WriteLine("输入的英文姓名长度是偶数");
            }
            else
            {
                Console.WriteLine("输入的英文姓名长度是奇数");
            }

            //作业九：请输入一个姓名，然后输出其姓氏的哈希值。
            //哈希值是一个整数值，可以通过调用字符串的GetHashCode方法来获取。
          Console.WriteLine("请输入一个需要输出姓氏哈希值的姓名：");
          string inputName5 = Console.ReadLine(); //读取用户输入的姓名 
          int hashCode = inputName5[0].GetHashCode(); //获取姓氏的哈希值
          Console.WriteLine("姓氏的哈希值为: " + hashCode);

            //作业十：输入一句英文短语，查找其中字母”b”的数量。
            Console.WriteLine("请输入一句需要计算字母'b'数量的英文短语：");
            string inputPhrase = Console.ReadLine(); //读取用户输入的英文短语
            int countB = 0;
            foreach (char c in inputPhrase)
            {
                if (c == 'b' || c == 'B')
                {
                    countB++;
                }
            }
                        Console.WriteLine("字母'b'的数量为: " + countB);


            #endregion


            Console.ReadLine();
        }
    }
}
