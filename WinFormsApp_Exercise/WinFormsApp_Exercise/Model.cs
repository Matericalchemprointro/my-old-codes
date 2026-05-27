using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp_Exercise
{
    //定义标准的事件委托（现代csharp推荐使用EventHandle或自定义委托）
    //题目要求传递字符串参数，如通电断电我们定义一个带参数的委托
    public delegate void StatusChangedHandler(string message);

    public class MyControl
    {
        //细节1：使用属性器并加入封装
        public event StatusChangedHandler EventOn;
        public event StatusChangedHandler EventOff;

        // 5. 题目要求：调用 MyOn("通电") 方法
        public void MyOn(string status)
        {
            // 输出第一阶段：“通电” => “机器启动”
            string msg = $"“{status}” => “机器启动”";

            // 细节 2：使用 ?. 语法糖进行空检查，安全地引发事件（发布）
            EventOn?.Invoke(msg);
        }

        // 5. 题目要求：调用 MyOff("断电") 方法
        public void MyOff(string status)
        {
            // 输出第一阶段：“断电” => “机器停止运行”
            string msg = $"“{status}” => “机器停止运行”";

            EventOff?.Invoke(msg);
        }
    }



    public class Camera
    {
        // 细节 3：使用只读字段保存依赖，体现依赖注入思想
        private readonly MyControl _control;

        // 题目要求 1：定义构造函数 Camera(MyControl c)
        public Camera(MyControl c)
        {
            // 细节 4：防御性变空检查
            _control = c ?? throw new ArgumentNullException(nameof(c));

            // 题目要求 4：在构造函数中 EventOn 事件订阅 ShowOn 方法
            _control.EventOn += ShowOn;

            // 题目要求 4：在构造函数中 EventOff 事件订阅 ShowOff 方法
            _control.EventOff += ShowOff;
        }

        // 题目要求 3：定义方法 ShowOn
        public void ShowOn(string previousMessage)
        {
            // 细节 5：字符串插值（$""）的高效拼接，输出最终整条链路
            Console.WriteLine($"{previousMessage} => “摄像机正常拍照”");
            System.Diagnostics.Debug.WriteLine($"{previousMessage} => “摄像机正常拍照”");
        }

        // 题目要求 2：定义方法 ShowOff
        public void ShowOff(string previousMessage)
        {
            Console.WriteLine($"{previousMessage} => “摄像机停止拍照”");
            System.Diagnostics.Debug.WriteLine($"{previousMessage} => “摄像机停止拍照”");
        }
    }

    internal class Model
    {
    }
}
