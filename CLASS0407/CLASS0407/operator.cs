using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLASS0407
{
    internal class @operator
    {
        /// <summary>
        /// 无参数，无返回值的方法
        /// 方法名是fun1，方法体就是小括号里的东西是空的
        ///也就是在这个操作方法里封装一个
        ///封装一个九九乘法表的功能
        /// </summary>
        /// <param name="x"></param>
        public void fun1 () 
        {
            //做一个九九乘法表
            for (int i = 1; i <= 9; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write($"{j}*{i}={i*j}\t");
                }
                Console.WriteLine();
            }


        }


        /// 有参数，无返回值的方法
        public void fun2(int row) {
            //第一层做一个等腰三角形，第二层做一个正方形
            for (int i = 1; i <= row; i++)
            {
                for(int j = 1;j <= row-i; j++)
                {
                    Console.Write(" ");
                }
                for (int j = 0; j < 2*i-1; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

        }

        public void fun3()
        {
            //有返回值，无参数的方法
            Console.WriteLine("正方形的边长是：");
            int num = Convert.ToInt32(Console.ReadLine());//在控制台输入一个整数，计算这个数的平方并输出结果
            int result = num * num;
            Console.WriteLine($"你输入的数的平方是：{result}");
        }
         public int fun4(int num1,int num2)//方法fun4返回值类型是int
        {
            //有参数，有返回值的方法
            int result = num1 + num2;
            return result;//在控制台输入两个整数，计算这两个数的和并输出结果
        }
        public void fun5()
        {
            //在fun4方法的基础上，封装一个功能，调用fun4方法来实现两个数的加法运算
            Console.WriteLine("请输入第一个整数：");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("请输入第二个整数：");
            int num2 = Convert.ToInt32(Console.ReadLine());
            int result = fun4(num1, num2);
            Console.WriteLine($"你输入的两个数的和是：{result}");
        }
        /// <summary>
        /// 有多个参数返回值的方法
        /// 在括号中间的 位置可以备注参数的意义，方便调用者理解这个方法的功能
        /// </summary>
        /// <param name="n1">长</param>
        /// <param name="n2">宽</param>
        /// <param name="n3">高</param>
        public void fun6(int n1,int n2,int n3)
        {
            int v = n1* n2 * n3;
        }
        /// <summary>
        /// 有参数有返回值的方法
        /// </summary>
        /// <param name="n1"></param>
        /// <param name="n2"></param>
        /// <param name="n3"></param>
        /// <returns></returns>
        public int fun7(int n1,int n2,int n3)
        {
            int v = n1 * n2 * n3;
            return v;
        }
        /// <summary>
        /// 生成一个1到100之间的随机整数，无参数有返回值的方法
        /// </summary>
        /// <returns></returns>
        public int fun8()
        {
            Random r = new Random();
            int n1 = r.Next(1, 101);//生成一个1到100之间的随机整数
            return n1;//在有返回值的时候必须要有return语句接受
        }



    }
    
}
