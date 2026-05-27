using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    /// <summary>
    /// 泛型电脑工厂：专门传家实现了IComputer接口的电脑，需要在原有创建的类上加上一个static
    /// </summary>
    public static class ComputerFactory
    {
        //泛型工厂方法：T必须是电脑类型且有无参构造函数
        //先写一个无参，因为默认，带有参后需要自己添加，然后传入产品信息
        public static T CreateComputer<T>()where T : new()
        {
            return new T();
        }
        //带参版本：更实用，可以直接传入品牌、型号、价格
        public static T CreateComputer<T>(string brand, string model,decimal price)where T : class
        {
            if (typeof(T) == typeof(Desktop))
            {
                return new Desktop(brand, price, model) as T;
            }
            if(typeof(T) == typeof(Laptop))
            {
                return new Laptop(brand, model, price) as T;
            }
            throw new ArgumentException("不支持的电脑类型");

        }
    }
}
