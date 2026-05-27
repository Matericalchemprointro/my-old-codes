using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    /// <summary>
    /// 台式机类实现鼠标接口
    /// </summary>
    public class Desktop:IMouse
    {
        /// <summary>
        /// 属性：型号、价格、品牌
        /// </summary>
        public string Model { get; set; }

        public decimal Price { get; set; }

        public  string Brand { get; set; }

        //构造函数：初始化属性
        public Desktop(string model, decimal price,string brand)
        {
            this.Brand = brand;
            this.Price = price;
            this.Model = model;
        }

        //要在台式机里面实现鼠标垫功能
        public void LeftClick()
        {
            Console.WriteLine($"{Brand}台式机，左键选中点击目标");
        }

        public void RightClick()
        {
            Console.WriteLine($"{Brand}台式机，右键选中点击目标");
        }

        //输出题目要求的台式机的各项信息的一个方法
        public void PrintInfo()
        {
            Console.WriteLine($"品牌为{Brand}的电脑型号为{Model}，价值为{Price}元的台式电脑具备发送吱吱吱的功能");

        }
    }
}
