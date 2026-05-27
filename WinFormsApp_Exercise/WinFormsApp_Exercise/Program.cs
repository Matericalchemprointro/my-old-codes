using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp_Exercise
{
    internal static class Program
    {
        public static class MathTool
        {
            // 练习 3 要求：在 program 类（此处抽象为标准工具类）中定义 MathData 方法
            // 细节 6：利用只读跨度 Span<int> 或常规 int[]，配合 Func 委托实现策略模式
            public static void MathData(int[] arr, Func<int, int> myFun)
            {
                if (arr == null || myFun == null) return;

                List<string> results = new List<string>();
                foreach (var item in arr)
                {
                    // 细节 7：动态执行传入的策略（平方或翻10倍）
                    int calcResult = myFun(item);
                    results.Add(calcResult.ToString());
                }

                // 格式化输出
                string output = $"处理结果: [{string.Join(", ", results)}]";
                Console.WriteLine(output);
                System.Diagnostics.Debug.WriteLine(output);
            }
        }











        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
