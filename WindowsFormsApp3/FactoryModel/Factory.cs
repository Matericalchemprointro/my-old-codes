using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryModel
{
    /// <summary>
    /// 工厂类,负责生产不同类型的饮料，当前用的是静态工厂模式（简单工厂）
    /// 每次新增饮料，都要修改工厂类，加新的 case
    /// 违反了「开闭原则」：对扩展开放、对修改关闭
    /// 泛型工厂模式是利用 C# 的泛型（T），让工厂不再需要写死所有类型，而是可以通过泛型参数动态创建对象。
    /// </summary>
    public class Factory
    {
        //定义一个静态的再返回一个接口
        public static IPopDrink CreateDrink(string name)
        {
            IPopDrink drink = null;
            switch (name)
            {
                case "kl":
                    return new CKL();
                    break;
                case "xb":
                    return new CXB();
                    break;
                case "hc":
                    return new CHC();
                    break;
                case "sn":
                    return new CSN();
                    break;
                default:
                    break;
            
            }
            return drink;
        }
        //定义工厂怎么加工饮料
        public IPopDrink Drink;

    }
}
