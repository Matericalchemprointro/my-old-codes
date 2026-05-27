using System;
using System.Collections.Generic;
using System.Text;

namespace NumberGroup001
{
    internal class FileName
    {
        static void Main(string[] args)
        {
            #region 乱七八糟的东西
            //聲明數組 同時分配空間五個元素
            //int[] nums = new int[5];
            //string[] names = new string[5];
            //char[] sex = new char[5];
            //bool[] jerry = new bool[5];
            ////聲明數組 同時分配空間五個元素 並且初始化
            //int[] ierry = { 1, 2, 3, 4, 5 };

            //分步賦值
            //names[0] = "Tom";
            //names[1] = "Joy";
            //names[2] = "Jenny";
            //names[3] = "Lisa";
            //names[4] = "Peggy";

            #endregion

            #region 偶数
            /* int[] Jenny = { 32, 45, 18, 79, 100, 44, 31, 27, 71, 49 };
             int countEven = 0;
             int evenSum = 0;
             foreach (var i in Jenny)
             {
                 if (i % 2 == 1)//作业1：现有一组数(32,45,18,79,100,44,31,27,71,49),请输出对应奇数索引的数据.
                 {
                     Console.WriteLine("Jenny" + i);
                 }
                 else
                 {
                     evenSum += i;
                     countEven++;//作业2：请输出其中偶数的数量.
                 }
                 Console.WriteLine("偶数有几个：" + countEven);
                 Console.WriteLine("偶数和为：" + evenSum);//作业3：请计算对应偶数索引的数据之和
                 Console.WriteLine("偶数平均值为：" + (evenSum / countEven)); //作业4请计算对应偶数索引的数据的平均值.
             }
             // 作业5：请逆序输出所有数据
             foreach (int n in Jenny.Reverse())
                 Console.WriteLine(n + " ");*/

            #endregion

            #region 十随机数出偶数
            /*Random random = new Random();
            int[] Joy = new int[10];
            int Joycount = 0;
            foreach (int j in Joy)
            {
                Joy[j] = random.Next(1, 100);//生成1-100的随机数
                if (Joy[j] % 2 == 0)
                {
                    Console.WriteLine("1-100中偶数" + Joy[j]);
                    Joycount++; //第八题：计算其偶数的数量,并打印数组中所有数据。
                }

            }
            Console.WriteLine("1-100中偶数的数量" + Joycount);//统计偶数的数量
            //计算其最大值,并打印数组中所有数据。
            Console.WriteLine(Joy.Max());
            //然后按从小到大排序后输出*/










            #endregion

            #region 作业一
            /* // 现有一组数(32,45,18,79,100,44,31,27,71,49),请输出对应奇数索引的数据.
             int [] Tom = { 32, 45, 18, 79, 100, 44, 31, 27, 71, 49 };
             int[] num1 = new int[10]; // 声明10个数组
             int Count = 0; // 声明变量用于最后存储偶数的数量
             Console.WriteLine("偶数");
             // 遍历数组
             foreach (var item in Tom)
             {
                 // 判断偶数
                 if (num1[item] % 2 == 1)
                 {
                     Count++;
                     Console.WriteLine("\n数组中的奇数为："+item);// 输出奇数
                 }
             }*/

            #endregion

            #region 作业二
            /*//作业1：现有一组数(32,45,18,79,100,44,31,27,71,49),请输出其中偶数的数量.
            int[] Jenny = { 32, 45, 18, 79, 100, 44, 31, 27, 71, 49 };
            int countEven = 0;
            foreach (var i in Jenny)// 遍历数组
            {
                if (i % 2 == 0)//筛选出偶数
                {
                    countEven++;//统计偶数的数量
                }
                Console.WriteLine("偶数有几个：" + countEven);// 输出偶数的数量
            }*/
            #endregion

            #region 作业三
            /*//现有一组数(32,45,18,79,100,44,31,27,71,49),请计算对应偶数索引的数据之和
            int[] Jenny = { 32, 45, 18, 79, 100, 44, 31, 27, 71, 49 };// 声明数组
            int evenSum = 0;// 声明变量用于存储偶数的和
            foreach (var i in Jenny)// 遍历数组
            {
                if (i % 2 == 0)//筛选出偶数
                {
                    evenSum += i;// 计算偶数的和
                }
                Console.WriteLine("偶数和为：" + evenSum);// 输出偶数的和
            }*/


            #endregion

            #region 作业四
            /*//现有一组数(32, 45, 18, 79, 100, 44, 31, 27, 71, 49),请计算对应偶数索引的数据的平均值.
            int[] Tom = { 32, 45, 18, 79, 100, 44, 31, 27, 71, 49 };// 声明数组
            int evenSum = 0;// 声明变量用于存储偶数的和
            int countEven = 0;// 声明变量用于存储偶数的数量
            foreach (var i in Tom)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine("Jenny" + i);
                    countEven++;
                }
            }
            Console.WriteLine("偶数的平均数为："+(evenSum/ countEven) );
            */
            #endregion

            #region 作业五
            /*//现有一组数(18,27,31,32,40,45,49,71,79,100)请逆序输出所有数据.
            int[] Tom = { 18, 27, 31, 32, 40, 45, 49, 71, 79, 100 };// 声明数组，中括号要放在数组命名前面
            foreach (int n in Tom.Reverse())// 逆序输出数组中的数据
                Console.WriteLine(n + " ");
            */
            #endregion

            #region 作业六
            /* //现有一组数(18,27,31,32,40,45,49,71,79,100),请将首位互调位置后，再输出所有数据
             int[] Tom= {18, 27, 31, 32, 40, 45, 49, 71, 79, 100 };// 声明数组
             int n = Tom[0];// 将数组的第一个元素存储在变量n中
             Tom[0] = Tom[Tom.Length - 1];// 将数组的最后一个元素赋值给数组的第一个元素
             Tom[Tom.Length - 1] = n;// 将变量n的值赋值给数组的最后一个元素*/
            #endregion

            #region 作业七
            //现有一组数(18, 27, 31, 32, 40, 45, 49, 71, 79, 100),请按如下方式互调位置后，再输出所有数据。
            /* int[] Tom = { 18, 27, 31, 32, 40, 45, 49, 71, 79, 100 };// 声明数组

             Array.Reverse(Tom);// 将数组中的元素进行反转

             foreach (var item in Tom)
             {
                 Console.WriteLine($"数组反转后为：{item}  ");  
             }*/

            #endregion

            #region 作业八
            /*//生成10个随机数（1-100）并存入数组，然后计算其偶数的数量,并打印数组中所有数据。
            Random random = new Random();// 创建Random对象用于生成随机数
            int[] Joy = new int[10];// 声明一个长度为10的整数数组用于存储随机数
            int Joycount = 0;// 声明变量用于统计偶数的数量
            foreach (int j in Joy)// 遍历数组
            {
                Joy[j] = random.Next(1, 100);//生成1-100的随机数
                if (Joy[j] % 2 == 0)// 判断是否为偶数
                {
                    Console.WriteLine("1-100中偶数" + Joy[j]);// 输出偶数
                    Joycount++; // 统计偶数的数量
                }
            }*/
            #endregion

            #region 作业九
            /* //生成10个随机数（1-100）并存入数组，然后计算总和,并打印数组中所有数据。
             Random random = new Random();
             int[] Joy = new int[10];
             int JoySum = 0;
             foreach (int j in Joy)
             {
                 Joy[j] = random.Next(1, 100);//生成1-100的随机数
                 Console.WriteLine("随机数为：" + Joy[j]);
             }*/

            #endregion

            #region 作业十
            /*//生成10个随机数（1 - 100）并存入数组，然后计算其平均值,并打印数组中所有数据。
            Random random = new Random();
            int[] Joy = new int[10];
            int Joycount = 0;
            foreach (int j in Joy)
            {
                Joy[j] = random.Next(1, 100);//生成1-100的随机数
            }
            Console.WriteLine("1-100中偶数的数量" + Joycount);//统计偶数的数量
                                                        //计算其最大值,并打印数组中所有数据。*/


            /*Random random = new Random();
                int[] Joy = new int[10];
                int Joycount = 0;
                foreach (int j in Joy)
                {
                    Joy[j] = random.Next(1, 100);//生成1-100的随机数
                    if (Joy[j] % 2 == 0)
                    {
                        Console.WriteLine("1-100中偶数" + Joy[j]);
                        Joycount++; 
                    }
                }
                Console.WriteLine("1-100中偶数的数量" + Joycount);//统计偶数的数量
                Console.WriteLine("偶数的平均数为："+(evenSum/ countEven) );*/
            #endregion

            #region 作业十一
            //.生成10个随机数（1-100）并存入数组，然后计算其最大值,并打印数组中所有数据。
            /*Random random = new Random();
                int[] Joy = new int[10];
                int Joycount = 0;
                foreach (int j in Joy)
                {
                    Joy[j] = random.Next(1, 100);//生成1-100的随机数
                    if (Joy[j] % 2 == 0)
                    {
                        Console.WriteLine("1-100中偶数" + Joy[j]);
                        Joycount++; 
                    }

                }
                Console.WriteLine("1-100中偶数的数量" + Joycount);//统计偶数的数量
                //计算其最大值,并打印数组中所有数据。
                Console.WriteLine(Joy.Max());*/


            #endregion

            #region 作业十二
            //生成10个随机数（1-100）并存入数组，然后计算其最小值,并打印数组中所有数据。
            /*Random random = new Random();
                int[] Joy = new int[10];
                int Joycount = 0;
                foreach (int j in Joy)
                {
                    Joy[j] = random.Next(1, 100);//生成1-100的随机数
                    if (Joy[j] % 2 == 0)
                    {
                        Console.WriteLine("1-100中偶数" + Joy[j]);
                        Joycount++; 
                    }

                }
                Console.WriteLine("1-100中偶数的数量" + Joycount);//统计偶数的数量
                //计算其最大值,并打印数组中所有数据。
                Console.WriteLine(Joy.Min());*/
            #endregion


            #region 作业十三
            //生成10个随机数（1 - 100）并存入数组，然后按从小到大排序后输出。
            /*Random random = new Random();
            int[] Joy = new int[10];
            int Joycount = 0;
            foreach (int j in Joy)
            {
                Joy[j] = random.Next(1, 100);//生成1-100的随机数
                if (Joy[j] % 2 == 0)
                {
                    Console.WriteLine("1-100中偶数" + Joy[j]);
                    Joycount++; 
                }

            }
            Console.WriteLine("1-100中偶数的数量" + Joycount);//统计偶数的数量
            //然后按从小到大排序后输出*/

            #endregion

            #region 作业十四
            //有一个数组已存数据(97,85,76),请输入一个1-100之间的整数，然后插入到合适位置，确保插入后仍是从大到小的顺序，最后输出数组中所有数据。

            /*int[] arr14 = { 97, 85, 76 };
            
            int num = Convert.ToInt32(Console.ReadLine());

            // 1. 扩容数组
            Array.Resize(ref arr14, arr14.Length + 1);
            // 2. 放入新数据
            arr14[arr14.Length - 1] = num;
            // 3. 排序 (默认从小到大)
            Array.Sort(arr14);
            // 4. 反转 (变成从大到小)
            Array.Reverse(arr14);

            Console.WriteLine("插入后的结果: " + string.Join(", ", arr14));*/
            #endregion

            #region 作业十五
            //有一个数组已存数据(23,85,97,76,45),请输入要修改的数据(1-100)和修改后的数据(1-100),如果找到了，就执行修改，否则提示修改失败，最后输出数组中所有数据。

            /* int[] arr15 = { 23, 85, 97, 76, 45 };//
             Console.Write("旧数据: ");
             int oldVal = Convert.ToInt32(Console.ReadLine());
             Console.Write("新数据: ");
             int newVal = Convert.ToInt32(Console.ReadLine());

             bool found = false;
             for (int i = 0; i < arr15.Length; i++)
             {
                 if (arr15[i] == oldVal)
                 {
                     arr15[i] = newVal;
                     found = true;
                     break; 
                 }
             }

             if (found)
                 Console.WriteLine("修改成功，结果: " + string.Join(", ", arr15));
             else
                 Console.WriteLine("修改失败，未找到该数据。");*/


            #endregion

            #region 作业十六
            //有一个数组已存数据(23,85,97,76,45),请输入要删除的数据(1-100),如果找到就删除，最后输出数组中所有数据。
            /*Console.WriteLine();
            int[] arr16 = { 23, 85, 97, 76, 45 };
            Console.Write("请输入要删除的数据: ");
            int delVal = Convert.ToInt32(Console.ReadLine());

            // 使用 List 方便删除，或者手动移动数组元素
            System.Collections.Generic.List<int> list16 = new System.Collections.Generic.List<int>(arr16);

            if (list16.Contains(delVal))
            {
                list16.Remove(delVal);
                arr16 = list16.ToArray(); // 转回数组
                Console.WriteLine("删除成功，结果: " + string.Join(", ", arr16));
            }
            else
            {
                Console.WriteLine("未找到该数据，删除失败。");
            }
*/

            #endregion

            #region 作业十七
            //用数组存储10个同学的姓名，然后实现随机点名的游戏。
            Console.WriteLine("随机点名 ---");
            string[] names = { "橘子", "汽水", "菜菜", "小八", "乌萨", "周八", "老九", "郑十", "陈十一", "褚十二" };

            Random rand = new Random();
            int index = rand.Next(0, names.Length); // 生成 0 到 9 的随机数

            Console.WriteLine("被点到的同学是: " + names[index]);

            Console.WriteLine("\n退出");
            Console.ReadKey();
            #endregion


            Console.ReadLine();
        }

    }
}

