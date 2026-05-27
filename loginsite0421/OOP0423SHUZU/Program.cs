using System;
using System.Collections;
using System.Collections.Generic;//
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OOP0423SHUZU.Program;
//using System.Collections.Generic;这个是泛型的命名空间，里面有List<T>、Dictionary<TKey, TValue>等泛型集合类，否则会不认识


namespace OOP0423SHUZU
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            test2();
            Console.ReadLine();
        }


        static void test1()
        {
            int[] arr = new int[5];
            arr[0] = 1;
            arr[1] = 2;
            arr[2] = 3;
            arr[3] = 4;
            arr[4] = 5;
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }
            //使用集合的方法是，先引用命名空间using System.Collections.Generic;

            //创建一个集合对象
            ArrayList al = new ArrayList();

            //数组的常用方法和属性
            al.Add(1);//这里面就用object这个类型来存储数据，它像是中文里的东西，它可以指任何东西

            al.Add("hello");

            al.Add('男');

            al.Add(3.14);

            //arr.Sort();//排序，注意：如果集合中有不同类型的数据，就不能排序，会报错

            al.Reverse();//反转

            al.RemoveAt(0);//删除索引为0的元素

            al.AddRange(new object[] { "sadhuadias", "sadhuadias" });//添加一个集合

            //al.Clear();//清空集合

            al.InsertRange(2, al);//在索引为2的位置插入集合al

            al.IndexOf("sadhuadias");//返回索引值


            //遍历集合
            for (int i = 0; i < al.Count; i++)//这里的Count是集合的长度可以写Length
            {
                Console.WriteLine(al[i]);
            }


            //属性
            Console.WriteLine($"输出这个数组的长度和容量：{al.Count}，{al.Capacity}");
            //方法
            Console.WriteLine($"al.Contains(1)：{al.Contains(1)}");

            //也可以用foreach遍历集合
            foreach (var item in al)
            {
                Console.WriteLine(item);
            }
        }
        static void test2()
        {
            //ArrayList是通过索引方式获取数据，当索引发生变化，要精确获取到对应数据就比较麻烦，
            //能否有一种方式不管索引怎么发生变化，都可以通过名称或键找到对应的数据呢？
            //HashTable则可以解决此类型问题,他有两个重要的参数是值和键，键是唯一的，值可以重复
            Hashtable ht1 = new Hashtable();
            ht1.Add("001", "张三");
            ht1.Add("002", "李四");
            ht1.Add("003", "王五");
            Console.WriteLine(ht1["001"]);//如果是字在前面就要强制int转化类型
            //调用它的属性
            //后面那些查找的方法都是查找的意思，contains是包含的意思，key是钥匙就是键的意思，value是指值，返回值是bool类型
            Console.WriteLine($"ht1.Count: {ht1.Count}");//每个东西后面的那个点叫成员运算符
            Console.WriteLine($"ht1.ContainsKey(\"001\"): {ht1.ContainsKey("001")}");
            Console.WriteLine($"ht1.ContainsValue(\"张三\"): {ht1.ContainsValue("张三")}");
            //key的意思是钥匙就是键的意思，value是指值，contains是包含的意思，
            //containskey就是包含键的意思，containsvalue就是包含值的意思
            //这两个类都属于 .NET Framework 早期（.NET 1.x/2.0）的非泛型集合，它们最大的共
            //同点是存储的是 object 类型，这意味着在存取数据时会发生装箱（Boxing）和拆箱（Unboxing）操作，且没有编译时的类型检查。

            Hashtable scores = new Hashtable();
            scores.Add("Alice", 90);
            scores.Add("Bob", 85);
            scores.Add("Charlie", 92);
            scores.Add("David", 88);

            //遍历hashtable的三种方式
            foreach (var item in scores.Values)//遍历hashtable的值
            {
                Console.WriteLine($"Value: {item}");
            }
            foreach (var item in scores.Keys)//遍历hashtable的键
            {
                Console.WriteLine($"Key: {item}");
            }
            foreach (DictionaryEntry item in scores)//遍历hashtable的键值对,英文名字是DictionaryEntry，中文名字意译是字典条目
            {
                Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
            }
            //用遍历的方式，把这些值加在一起
            double totalScore = 0;
            foreach (object item in scores.Values)//可以把var改成object
            {
                int item1 = Convert.ToInt32(item);//如果是有双引号的字符串数字还真的要这样强转一下，为什么不能转64位呢？
                totalScore += item1;
            }
            Console.WriteLine($"Total Score: {totalScore}");

            //泛型才是现代的用法，hashtable是早期的用法，泛型的用法是Dictionary<TKey, TValue>，它是类型安全的，避免了装箱和拆箱操作。
            //如果要经常遍历的话，建议使用泛型的Dictionary<TKey, TValue>，它不会像Hashtable那样编译时才报错，也不会打乱顺序，查找时才有优势
            //List<string> list = new List<string>(); list.Add(123);//-> 编译直接报错，避免运行时崩溃。
            //以上这行代码会报错，vs的原因是没用命名空间，新建的时候就会自动添加以下的，但实际上无关，是严格按照类型检查的
            //using System.Collections.Generic;这个是泛型的命名空间，里面有List<T>、Dictionary<TKey, TValue>等泛型集合类，否则会不认识
            List<int> list = new List<int>(); list.Add(123);//只需要把这个string改成int就可以了，泛型的好处就是类型安全，避免了装箱和拆箱操作
            /*泛型集合                特点                                                       适用场景
            List<T> (最常用)  有序、可重复、索引访问                  普通列表、数组替代
            Queue<T>            先进先出                                               任务队列、消息处理（Enqueue()入队 / Dequeue()出队）
            Stack<T>                后进先出                                            撤销、层级逻辑
            Dictionary<,>           键唯一、查找快                             键值映射、快速查询
            HashSet<T>               自动去重                                           去重、成员判断
*/
            int num = list[0];//索引访问,内存自动增加和减少，可以用索引访问

            //遍历数组
            foreach (int item in list)
            {
                Console.WriteLine($"{item}");
            }

            //泛型的Dictionary<TKey, TValue>，它是高频使用的集合类，适合存储键值对数据，键是唯一的，值可以重复。
            //它的查找速度比Hashtable快，因为它是基于哈希表实现的。
            Dictionary<int, string> dic = new Dictionary<int, string>();
            dic.Add(1, "张三");
            dic.Add(2, "李四");
            dic.Add(3, "王五");
            dic.Add(4, "赵六");
            //内存无限所以可以用索引查找
            
            //遍历
            foreach (var item in dic)
            {
                Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
            }
            //根据键获取值,不需要类型转换
            string val = dic[0];//dic是字典的缩写，根据键获取值，用法类似hashtable
            //遍历数据
            foreach (int key in dic.Keys)
            {
                Console.WriteLine("key:{0}，value:{1}", key, dic[key]);
            }
            foreach (string value in dic.Values)
            {
                Console.WriteLine("value:{0}", value);
            }
            foreach (var item in dic)
            {
                Console.WriteLine(item.Key + ":" + item.Value);
            }

            //初始化器
               Dictionary<int, string> dics = new Dictionary<int, string>()
                {
                    {1,"星期一"},{2 ,"星期二"},{3,"星期三"}
                };
                

               /*Dictionary<string, Student> stus = new Dictionary<string, Student>
                {
                    {"zs",new Student{StudentName="张三",Gender=Gender.男 } },
                    {"ls",new Student{StudentName="李四",Gender=Gender.男 } },
                    {"xl",new Student{StudentName="小莉",Gender=Gender.女 } }
                };*/

            /*List<object>jerry = new List<object>();
            jerry.Add("jenny");
            jerry.Add(1);
            Console.WriteLine($"jennys idcard"+jerry);*/

            /*Queue<Student> queue = new Queue<Student>();//先进先出的队列，FIFO
            queue.Enqueue("乌萨奇");

            Stack<Student> stack = new Stack<Student>();
            stack.Select(null);

            SortedDictionary<TaskContinuationOptions> keys = MulticastNotSupportedException;

            CaseInsensitiveHashCodeProvider*/

            //泛型
            List<int> num1 = new List<int>();
            num1.AddRange(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 });
            num1.Sort();

            //字典的泛型
            //字典的输入是必须与定义时的一致，其他方面跟哈希表很像
            Dictionary<string,int>dj = new Dictionary<string, int>();
            dj.Add("dj啊圣", 1);
            dj.Add("唐五", 2);
            dj.Add("上课", 6);
            dj["上课"] = 10;//也可以这样直接给它赋值
            //intval = dj["唐五"];
            Console.WriteLine(dj.Count);//计算里面有多少个键值对
            //dj ["上课"]
            dj.Remove("上课");
            Console.WriteLine(dj.Count);
            bool ok = dj.Remove("122");
            if (ok) Console.WriteLine("没有也能删除，有问题");
            else Console.WriteLine("确实没问题");
            Console.WriteLine(val);
            // 遍历方式
            foreach (var k in dj.Keys)// 访问所有键
                Console.WriteLine(k);
            foreach (var k in dj.Values)
                Console.WriteLine(k);
            //dings ["张三") = 2;
            //dings ["张三"];





            //创建string类型的list数组


            Student stu1 = new Student();
            stu1.StuID = 1001;
            stu1.StuName = "张三";
            stu1.StuAge = 20;
            Student stu2 = new Student();
            stu2.StuID = 1002;
            stu2.StuName = "李四";
            stu2.StuAge = 20;
            Student stu3 = new Student();
            stu3.StuID = 1003;
            stu3.StuName = "王五";
            stu3.StuAge = 20;
            List<Student> lists = new List<Student>();
            lists.Add(stu1);
            lists.Add(stu2);
            lists.Add(stu3);
            foreach (Student item in lists)
            {
                Console.WriteLine("学号:" + item.StuID + ":姓名:" + item.StuName + "年龄:" + item.StuAge);
            }
            Console.WriteLine(lists.Count);

            //dictinary
            Student stu4 = new Student();
            
            stu4.StuID = 1001;
            stu4.StuName = "张三";
            stu4.StuAge = 20;
            Student stu5 = new Student();
            stu5.StuID = 1002;
            stu5.StuName = "李四";
            stu5.StuAge = 20;
            Student stu6= new Student();
            stu6.StuID = 1003;
            stu6.StuName = "王五";
            stu6.StuAge = 20;
            Dictionary<int,Student> dic2 = new Dictionary<int, Student>();
            dic2.Add(stu4.StuID,stu4);/////////////////////////////////////////////////////////
            dic2.Add(stu5.StuID, stu5);
            dic2.Add(stu6.StuID, stu6);
            foreach (KeyValuePair<int,Student > item in dic2)
            {
                Console.WriteLine($"学号：{item.Key}, 姓名：{item.Value.StuName}, 年龄：{item.Value.StuAge}");
                ShowMsg4($"学号：{item.Key}, 姓名：{item.Value.StuName}, 年龄：{item.Value.StuAge}");
            }
            Console.WriteLine(lists.Count);

            //泛型方法
            // 直接调用，传入字符串参数
            ShowMsg2("测试数据");

            // 也可以用变量传参
            string name = "张三";
            ShowMsg2(name);

            ShowMsg3(true);
            ShowMsg3(false);

            ShowMsg4(1001);       // 自动推断为 int
            ShowMsg4("测试");     // 自动推断为 string
            ShowMsg4(20.5);       // 自动推断为 double
            ShowMsg4(true);       // 自动推断为 bool

            //泛型类



        }

        static void test3()
        {
            string tmp = Console.ReadLine();//这样可以把一段输入的东西存储成字符串
            int num = Convert.ToInt32(tmp);//把字符串转换成整数
            int cnt = 0, cnt2 = 0;
            for (int i = 0;i<tmp.Length;i++)
            {
                if (tmp[i] >= '0' && tmp[i] <= '9')//判断是否是数字
                {
                    cnt++;
                }
                else if (tmp[i] >= 'a' && tmp[i] <= 'z')//判断是否是小写字母
                {
                    cnt2++;
                }
            }
            Console.WriteLine(cnt);
            Console.WriteLine(cnt2);


        }











        //泛型方法
        public static void ShowMsg2(string num)
        {
            Console.WriteLine($"传递的我参数值是{num},数据类型是{num.GetType()}");
        }

        public static void ShowMsg3(Boolean num)
        {
            Console.WriteLine($"传递的我参数值是{num},数据类型是{num.GetType()}");
        }

        public static void ShowMsg4<T>(T num)
        {
            Console.WriteLine($"传递的我参数值是{num},数据类型是{num.GetType()}");
        }


        // 玩法1：指定 T 为 int 类型（身份证号用整数）
        People<int> p1 = new People<int>();
        p1.studentID = 110101199001011234; // 给属性赋值
         int result1 = p1.Work(1001);    // 调用泛型方法，传int，返回int
        Console.WriteLine($"p1的身份证号：{p1.IdCard}，Work返回值：{result1}");


    // 玩法2：指定 T 为 string 类型（身份证号用字符串，避免长数字溢出）
        People<string> p2 = new People<string>();
        p2.IdCard = "110101199001011234";
        string result2 = p2.Work("程序员开发");
        Console.WriteLine($"p2的身份证号：{p2.IdCard}，Work返回值：{result2}");


    // 玩法3：用你之前定义的 Student 类作为 T 类型
        Student stu = new Student() { StuID = 1001, StuName = "张三", StuAge = 20 };
        People<Student> p3 = new People<Student>();
        p3.IdCard = stu; // 这里IdCard存的是Student对象
        Student result3 = p3.Work(new Student() { StuID = 1002, StuName = "李四", StuAge = 21 });
        Console.WriteLine($"p3的IdCard学生：{p3.IdCard.StuName}，Work返回的学生：{result3.StuName}");









        public class People<T>
        {
            // 泛型属性：类型由创建对象时指定
            public T IdCard { get; set; }

            // 泛型方法：参数和返回值都是 T 类型
            public T Work(T content)
            {
                return content;
            }
        }

        // 再定义 Student 类（学生）

        public enum Gender
        {
            男,
            女
        }
    }
}
