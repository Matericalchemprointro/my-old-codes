using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static OOP0421zhileixing.Program;

namespace OOP0421zhileixing
{
    public class Program
    {
        static void Main(string[] args)
        {
            Fun5();
            Console.ReadLine();

        }
        /// <summary>
        /// 理解 C# 中 “引用类型”的赋值机制,在 C# 的类（Class）中，赋值操作传递的是“地址”，而不是“数据本身”
        /// </summary>
        static void Fun1()//以后调用这下面的方法不要忘记写上下两个部分的小括号了
        {
            //第一步，先创建一个对象，系统会在堆Heap中开辟一个存储空间
            //堆的意思就是在一个屋子里的书的仓库，每次要放书时找一个空的地方然后放完会有一个地址
            //这个地方的位置就s1，是内存的地址或者说是门牌号
            student s1 = new student() { name = "张三" ,Height =170,Weight = 70};

            //第二步，创建一个新的引用类型变量s2，并将s1的地址赋值给s2,意思是去年张山和李斯是同一个身高体重
            //这里并没有在内存里再复制一份张三的数据！系统把 stu1 纸条上的门牌号，抄写了一份给了 stu2。
            //结果：现在 stu1 和 stu2 手里拿着的是同一个门牌号，它们指向的是同一个对象。
            student s2 = s1;
            Console.WriteLine($"去年张三{s1.name}的身高是{s1.Height}，体重是{s1.Weight}");
            Console.WriteLine($"去年张三儿子{s2.name}的身高是{s2.Height}，体重是{s2.Weight}");

            //第三步，修改 stu2 的属性值 ,程序顺着 stu2 手里的地址找到那间屋子，把里面的姓名，身高和体重改了。
            s2.name = "李四";
            s2.Height = 180;
            s2.Weight = 80;
            Console.WriteLine($"今年张三改名为{s1.name}的身高是{s1.Height}，体重是{s1.Weight}");
            Console.WriteLine($"今年张三儿子改名为{s2.name}的身高是{s2.Height}，体重是{s2.Weight}");
            //输出的结果都是李四，因为stu1和stu2指向的是同一个对象，就是同时顺着stu1和stu2手里的地址找到的那个屋子，屋子里只有一份数据，所以stu1和stu2的属性值都是一样的。
            //正是 C# 中最容易让人困惑的“浅拷贝”陷阱。

            //第四步，如果不想改变其中一个数据的值，可以创建一个新的对象，并将原对象的属性值复制过去
            student s3 = new student() { name = "张三", Height = 170, Weight = 70 };
            s3.Weight = 170;
            s3.Height = 70;
            Console.WriteLine("--------------两人白日飞升羽化成仙-----------------");
            Console.WriteLine($"明年张三升天为{s3.name}的身高是{s3.Height}，体重是{s3.Weight}");
            Console.WriteLine($"明年张三儿子升天为{s2.name}的身高是{s2.Height}，体重是{s2.Weight}");

            //第五步也可以在student类中写一个Clone方法，来实现深拷贝
            // 添加一个克隆方法
            student s5 = new student() { name = "王五", Height = 170, Weight = 70 };
            // 想要备份？直接调用 Clone()
            student s4 = s5.Clone(); // s4 是一个全新的对象，数据和 s5 一样
            s5.Height = 180;
            Console.WriteLine($"明年张三孙子为{s4.name}的身高是{s4.Height}，体重是{s4.Weight}"); 
        }

        static void Fun2() {//装箱，和拆箱，不是简单的赋值
            //C# 的世界里住着两类人，一类是“穷小子”（值类型，如 int），住在栈里；
            //一类是“大富豪”（引用类型，如 object），住在堆里。
            //它们的生活方式完全不同，不能直接互通。
            //int就是一个充气娃娃，要交给object这个富豪，就必须先打包发货才能给他，因为富豪在国外
            int num = 10;      // 手里拿着一个裸体的充气娃娃
            object obj = num;  // 系统：新建纸箱 -> 复制充气娃娃进去 -> 封箱 -> 交给obj
            
            //但这个过程也需要一定的成本代价： 打包需要买纸箱（分配内存），还需要花时间打包（性能消耗）。
            //而且拆快递的过程也是暴力拆快递的，强制转换的过程，老师说过是有风险的
            //风险就是如果你拆错了快递箱，拆成了别的东西，拿出来的只能是三上悠亚类型的充气娃娃，而不是陀地类型的。
            int num1 = 10;         // 手里拿着苹果 10
            object obj1 = num1;     // 装箱：把 10 复制进箱子
            Console.WriteLine($"装箱前的充气娃娃是 {num},装箱子里的充气娃娃是 {obj},暴力拆箱后的充气娃娃是{obj1}");
            //因为两个都是int所以拆箱是安全的最后成功了，但如果拆错了把int当成string就会报错
            int age = 25;
            object obj2 = age;
            //string name = (string)obj2;System.InvalidCastException:“无法将类型为“System.Int32”的对象强制转换为类型“System.String”。”
            //Console.WriteLine($"拆错类型的{obj2}");

            //另外装箱（申请内存+复制数据）和拆箱(查找内存+强行转换+复制数据)的过程会消耗性能，尤其是在循环中频繁装箱和拆箱，会导致性能下降
            //除非是需要反射的场景否则尽量少用，多用值类型和泛型来避免装箱和拆箱，如果不得不处理旧代码，一定要用 is 或 as 先判断一下类型：
            if (obj is int)//先判断类型再拆箱
            {
                int realNum = (int)obj; // 确保安全后再拆
            }

            //如果没填入公式所需要的基本条件在术语上不叫“重载错误”，而叫“缺少实例化”。
            //List<int> 盒子名字 = new List<int>();第一步先用初级用法试试，先list一个newlist，然后准备一个数组
            List<int> numbers = new List<int>();//创建一个空的List<int>对象，名字叫numbers
            //最主要的是如果想在new list 后面加入一些内容是要把小括号改成大括号
            int[] array = { 1, 2, 3, 4, 5 };//数组是值类型，list是引用类型，数组的地址传给list，list就可以访问数组里的数据了
            numbers.AddRange(array);//把数组里的数据添加到List<int>里

            //第二个泛型list的进阶用法，AddRange 里面不仅可以填数组，还可以填任何“能被遍历”的东西。
            //比如你想把一个列表里“大于 5”的数字挑出来，批量加进去或者把一坨东西加进去
            List<int> numbers2 = new List<int>();
            //最重要的是如果你想在new list 后面加入一些内容是要把小括号改成大括号
            List<int> numbers3 = new List<int> { 1,2,3,4,5,6,7,8,9};
            //接下来就是把number3的数字加入到numbers2里
            numbers2.AddRange(numbers3);
            Console.WriteLine("输出的numbers2内容："+numbers2);
            //输出的numbers2内容：System.Collections.Generic.List`1[System.Int32]
            //哎呀翻车了，难道这里的numbers2不是一个数组吗？其实不是，List<int>是一个泛型集合类型，
            //它的ToString()方法默认输出的是类型名，而不是集合中的元素。
            Console.WriteLine($"输出的numbers2内容：{string.Join(",", numbers2)}");
            //这样就可以把numbers2里的元素输出出来了，输出的numbers2内容：1,2,3,4,5,6,7,8,9

            //下一个高级的使用方法是用LINQ来筛选出大于5的数字，然后加入到numbers2里
            numbers2.AddRange(numbers3.Where(n => n > 5));
            Console.WriteLine($"输出的numbers2内容：{string.Join(",", numbers2)}");
            //还是翻车了，没有清空原来的numbers2，所以输出的numbers2内容：1,2,3,4,5,6,7,8,9,6,7,8,9，
            //因为上一步已经把numbers3里所有的数字加入到numbers2里了，所以numbers2里有重复的数字。
            numbers2.Clear();//// 在再次添加之前先清空
            numbers2.AddRange(numbers3.Where(n => n > 5));
            Console.WriteLine($"输出的numbers2内容：{string.Join(",", numbers2)}");
            //为什么要用where呢？？ 在英语里是“在哪里”的意思，为什么变成了“筛选”？
            //其实在编程的世界里（特别是 LINQ）里，意思是 “凡是符合条件的”。


            //泛型就是广泛的类型List，为了安全，防止你往鞋架里塞苹果。

            //值类型就是int，double，bool，char，struct就像手里的现金给出去的是“复印件”，各玩各的，互不影响。

            //引用类型就是class，interface，delegate等给出去的是“钥匙”，大家开的是同一扇门。
        }

        static void Fun3() {
            //值类型和引用类型的方法参数传递
            //ref 是进去前必须有值（双向交流）；out 是进去前可以是空的(空手套白狼)，但出来时必须有值（纯输出）。
             int num1 = 10;//使用ref关键字，必须给参数赋初始值，不然出报错
            int num2 = 20;
            Console.WriteLine("调用changeNum方法前：num1:{0}，num2:{1}", num1, num2);
            ChangeNum(ref num1, ref num2);
            Console.WriteLine("调用changeNum方法后：num1:{0}，num2:{1}", num1, num2);
            //传递值类型参数时，方法内部对参数的修改不会影响到原始变量的值，因为值类型参数是通过复制传递的。
            //传递引用类型参数时，方法内部对参数的修改会影响到原始变量的值，因为引用类型参数是通过引用传递的。
            ChangedNum(num1); //执行完这个之后，这个内存就释放了，num1的值还是99，因为ChangedNum方法里只是修改了n的值，并没有修改num1的值
            Console.WriteLine("调用ChangedNum方法后：num1:{0}", num1);
            changNum(out num1, out num2); //使用out关键字，调用方法前不需要给参数赋初始值，但在方法内部必须对参数进行赋值，否则会报错
            Console.WriteLine($"调用changNum方法后：num1:{num1}，num2:{num2}");
        }

        static  void Fun4()
        {
            //枚举类型是值类型，枚举类型的变量可以直接赋值为枚举成员，也可以赋值为整数类型的值。
            //让代码更可读：用有意义的名字代替无意义的数字 / 字符串。让代码更安全：限制取值范围，杜绝无效值和笔误。让维护更简单：统一修改一处，所有地方同步生效。
            //枚举类型的底层类型可以是 byte、sbyte、short、ushort、int、uint、long 或 ulong，默认是 int。
            //本质上就是一个代码世界的下拉选项卡，等同于winform的combobox，里面的选项是固定的，不能随便添加新的选项。
            string inputStr = "Male";
            Gender genderFromStr = (Gender)Enum.Parse(typeof(Gender), inputStr);//如果字符串不在枚举类型的定义范围内，会抛出异常
            //注意字符串转成枚举时，连大小写都必须一致。
            Console.WriteLine($"转换后的性别枚举值为: {genderFromStr}");//这是把字符串转化为枚举类型的值，输出的是枚举类型的名字而不是数字
            int num1 = 1;
            Gender genderFromInt = (Gender)num1;//这是把整数转化为枚举类型的值，输出的是枚举类型的名字而不是数字，Male
            Console.WriteLine($"将整数转换成枚举值有记忆且时对应的值: {genderFromInt}");//所以可以理解枚举类型就是一个代码世界的下拉选项卡

            //下面是反向转换，把枚举类型的值转成字符串或者整数类型
            Gender myGender = Gender.TransgenderMale;//我在这个页面的最底下定义了七个性别
            string str = myGender.ToString();
            Console.WriteLine("枚举转字符串：" + str); // 输出：TransgenderMale
            // 枚举转数字，用小括号强制转 int
            int num = (int)myGender;
            Console.WriteLine("枚举转数字：" + num);//输出：6

            //上面的 Enum.Parse 遇到无效字符串会直接崩，实际开发中更推荐用 Enum.TryParse
            string input = "外星人"; // 无效字符串
            //只不过需要一个if的判断，TryParse方法会返回一个bool值，表示转换是否成功
            // 安全转换，失败不会报错，会返回 false
            if (Enum.TryParse(input, out Gender gender))
            {
                Console.WriteLine("转换成功：" + gender);
            }
            else
            {
                Console.WriteLine("转换失败，无效的性别");
            }

        }

        static void Fun5() {
            //课后作业

            //需求说明： 使用数组存放五位会员的积分 ，系统升级，请将原有积分进行备份，然后赠送每位会员500积分，编写程序输出积分情况

            int[] num1 = {100,200,300,400,500 };//先用一个存放也可以做成让用户输入的格式
            int[] num2 = new int[num1.Length];//复制的时候要创建一个
            Array.Copy(num1, num2, num1.Length);//下一章的内容
            for (int i = 0; i < num1.Length; i++)//如果在这要写实际的数字就要小于五
            {
                num2[i] +=500;
            }
           
            for(int i = 0; i < num1.Length; i++)
            {
                Console.WriteLine($"第{i + 1}位会员的原有积分为{num1[i]}现有积分为{num2[i]}");
            }

            //原作业一是要用winform的文本页面显示，而且是用户自定义的原有积分。怎么修改，算了有空再做这，先把后面的用控制台先草稿了。

            /*int[] originalPoints = { 1000, 2000, 1500, 3000, 2500 }; // 原有积分数组
                        int[] backupPoints = (int[])originalPoints.Clone(); // 备份原有积分数组
            for(int i = 0;i<originalPoints.Length;i++)//遍历数组
            {
                originalPoints[i] += 500; // 每位会员增加500积分
            }
            Console.WriteLine($"原有积分数组: {string.Join(", ", backupPoints)}");//先输出备份的积分数组，然后
            Console.WriteLine($"升级后积分数组: {string.Join(", ", originalPoints)}");//再输出系统升级后的积分数组*/


            //作业二：编写一个存储长方形（Rec）属性的结构 ，长（Length） 宽（Width） 实例化一个结构长方形，并计算面积 。
            //关键点：用结构体，是值类型，实例化不用new
            // 实例化结构体
            Rec myRec = new Rec();
            myRec.Length = 10;
            myRec.Width = 5;

            double area = myRec.GetArea();

            Console.WriteLine($"长方形的长: {myRec.Length}, 宽: {myRec.Width}");
            Console.WriteLine($"面积是: {area}");

 

            //作业三：编写程序使用数组存储班级5名学员的成绩，实现如下功能 ，因为某次计分失误，
            //需要为每位学员成绩提高5分 ，如果提分后学员成绩高于100分，按100分计 ，分别输出提分前和提分后每位学员的成绩。
            
            int[] scores = { 85, 90, 78, 92, 88 }; // 原始成绩数组
            int[] upScores = (int[])scores.Clone(); // 备份原始成绩数组

            for (int i = 0; i < upScores.Length; i++)
            {
                upScores[i] += 5; // 提高5分
                if (upScores[i] > 100)
                {
                    upScores[i] = 100; // 如果超过100分，按100分计
                }
            }

            Console.WriteLine("提分前的成绩: " + string.Join(", ", scores));
            Console.WriteLine("提分后的成绩: " + string.Join(", ", upScores));

            //作业四：生成设备ID为公司购买的3台不同型号的计算机进行编号 ，
            //编号的规则是“计算机型号+4位随机号” ，编号完毕后，输出每台计算机的信息

            string[] computerModels = { "ModelA", "ModelB", "ModelC" };
            Random random = new Random();// 创建随机数生成器

            for (int i = 0; i < computerModels.Length; i++)//其实也可以写小于等于4在想从第一个开始的时候
            {
                int randomNumber = random.Next(1000, 10000); // 生成4位随机数
                string deviceID = computerModels[i] + randomNumber;
                Console.WriteLine($"计算机型号: {computerModels[i]}, 设备ID: {deviceID}");
            }

            //作业五：需求说明 ，显示员工信息 ，实现项目经理给员工评分，思路是编写SE类查看评分窗
            //体中创建公有成员变量保存员工信息 ，SE对象数组 ，初始化员工信息并使用ListView控件显示 ，
            //编写Init()方法和UpdateView()方法 ，PM类添加Judge(SE se)方法，实现为员工评分 ，选中某员工，
            //双击打开评分窗体，实现事件处理方法
            
                string[] n1 = new string[5];
                string[] n2 = new string[5];
                DateTime dateTime = DateTime.Now;
                Random rnd = new Random();
                for (int i = 0; i < n1.Length; i++)
                {
                    Console.Write("请输入第{0}台计算机型号：", i + 1);
                    n1[i] = Console.ReadLine();
                    n2[i] = n1[i];
                }
                Console.WriteLine("***********设置计算机ID前************");
                Console.WriteLine("{0}\t{1}\t\t{2}", "计算机型号", "设备ID", "购买时间");
                for (int i = 0; i < n1.Length; i++)
                {

                    Console.WriteLine("{0}\t\t\t{1}\t{2}", n2[i], "", dateTime.ToString("yyyy-MM-dd"));
                }
                for (int i = 0; i < n1.Length; i++)
                {
                    int num = rnd.Next(1000, 10000);
                    n1[i] = n2[i] + "-" + num;
                }
                Console.WriteLine("\n***********设置计算机ID后************");
                Console.WriteLine("{0}\t{1}\t\t{2}", "计算机型号", "设备ID", "购买时间");
                for (int i = 0; i < n1.Length; i++)
                {
                    Console.WriteLine("{0}\t\t{1}\t{2}", n2[i], n1[i], dateTime.ToString("yyyy-MM-dd"));


                }
            














        }






























































































        struct Rec
        {
            public double Length;
            public double Width;

            // 计算面积的方法
            public double GetArea()
            {
                return Length * Width;
            }
        }


        static void ChangeNum(ref int a, ref int b)
        {
            a = 99;   // 修改 ref 参数的值
            b = 88;   // 修改 ref 参数的值
        }

        static void ChangedNum(int n)
        {
            n*=2; // 修改值类型参数的值，但不会影响原始变量
            Console.WriteLine($"在 ChangedNum 方法中，n 的值为: {n}");
        }

        //使用out关键字，调用方法前不需要给参数赋初始值，但在方法内部必须对参数进行赋值，否则会报错
        static void changNum(out int a, out int b) 
        {
            a = 6;   // 修改 out 参数的值
            b = 8;   // 修改 out 参数的值
            Console.WriteLine($"在 changNum 方法中，a 的值为: {a}, b 的值为: {b}");
        }


        public enum Gender {
            Male=1,

            Female=2,
            
            Nonbinary = 3 ,

            Genderqueer=4,

            Bigender=5,

            TransgenderMale=6,

            TransgenderFemale=7,


        }

        public enum Color { Red, Green, Blue, Gray }
        }

    
}
