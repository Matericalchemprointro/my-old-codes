using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class Laptop:IMouse, IKeyboard//类可以同时实现多个接口（比如笔记本同时实现 IMouse 和 IKeyboard）
    {
        // 属性：型号、价格、品牌
        public string Model { get; set; }
        public decimal Price { get; set; }
        public string Brand { get; set; }

        // 构造函数：初始化属性
        public Laptop(string brand, string model, decimal price)
        {
            Brand = brand;
            Model = model;
            Price = price;
        }

        // 实现鼠标左键点击
        public void LeftClick()
        {
            Console.WriteLine($"{Brand}笔记本：左键点击，选中目标");
        }

        // 实现鼠标右键点击
        public void RightClick()
        {
            Console.WriteLine($"{Brand}笔记本：右键点击，弹出菜单");
        }

        // 实现键盘打字
        public void Type(string content)
        {
            Console.WriteLine($"{Brand}笔记本正在输入：{content}");
        }
    }
}
