using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Linq521CONSOLE
{
   public class Program
    {
        static List<Fruit> fruitList = new List<Fruit>();//作用域要在方法里面
        static List<FruitAddress> fruitaddress = new List<FruitAddress>();//如果一定放在外面就要加static

        public static void InitfruitData()
        {
           

            Fruit f1 = new Fruit("荔枝", 99m, "red", "sweet", "4410");
            Fruit f2 = new Fruit("嘉宝果", 60m, "black", "sweet", "4210");
            Fruit f3 = new Fruit("苹果", 10m, "red", "sweet", "6110");
            Fruit f4 = new Fruit("葡萄", 20m, "green", "sweet", "6110");
            Fruit f5 = new Fruit("橙子", 9m, "orange", "sweet", "4110");
            Fruit f6 = new Fruit("Strawberry", 99m, "black", "sweet", "4210");
            Fruit f7 = new Fruit("Durian", 99m, "yellow", "sweet", "4410");
            Fruit f8 = new Fruit("菠萝蜜", 99m, "red", "sweet", "4410");
            Fruit f9 = new Fruit("龙舌兰", 99m, "red", "sweet", "3510");
            Fruit f10 = new Fruit("椰子", 99m, "green", "sweet", "4410");
            Fruit f11 = new Fruit("banana", 99m, "yellow", "sweet", "4410");
            fruitList.AddRange(new Fruit[] { f1, f2, f3, f4, f5, f6, f7, f8, f9, f10, f11 });//既要addrange的小括号也要大括号还要分号

            FruitAddress fa1 = new FruitAddress("4410", "海南");
            FruitAddress fa2 = new FruitAddress("4110", "江西");
            FruitAddress fa3 = new FruitAddress("4210", "湖北");
            FruitAddress fa4 = new FruitAddress("6110", "新疆");
            FruitAddress fa5 = new FruitAddress("3510", "墨西哥");
            fruitaddress.AddRange(new FruitAddress[]{fa1,fa2,fa3,fa4,fa5});

        }
        static void Main(string[] args)
        {
            InitfruitData();
            LinqData();
        }
        public static void LinqData()
        {
            #region Linq查询关键字大全
            ///ascending是按照数字顺序排列，descending是倒序排列

            #endregion

            Console.WriteLine("--- 1. 查询所有水果信息 ---");
            var allFruits = from f in fruitList
                                        select f;
            // 或者使用方法语法: list_fruit.ToList();

            foreach (var f in allFruits)
            {
                Console.WriteLine($"名称: {f.Name}, 价格: {f.Price}");
            }


            Console.WriteLine("\n--- 2. 查询海南的所有水果信息 ---");
            var dgFruits = from f in fruitList//将水果放入一个新列表中
                           join a in fruitaddress on f.AddressID equals a.AddressID
                           //join关键字就是将两个列表进行连接，on关键字就是指定连接的条件，equals关键字就是判断连接条件是否满足
                           //将水果列表和地址列表进行连接，连接条件是水果的地址ID等于地址列表的地址ID
                           where a.AddressName == "海南"//筛选出地址名称为海南的水果，where关键字就是增加数据筛选的条件
                           select f;//将筛选出的水果放入一个新列表中，select关键字就是将满足条件的数据放入一个新列表中

            foreach (var f in dgFruits)//遍历新列表中的水果
            {
                Console.WriteLine($"名称: {f.Name}, 价格: {f.Price}");
            }


            Console.WriteLine("\n--- 3. 查询所有水果信息（按价格降序排列） ---");
            var sortedFruits = from f in fruitList//from关键字就是将水果列表中的每一个水果放入一个新列表中
                                                orderby f.Price descending//orderby关键字就是指定排序的条件，descending关键字就是指定降序排列
                                               select f;

            foreach (var f in sortedFruits)
            {
                Console.WriteLine($"名称: {f.Name}, 价格: {f.Price}");
            }

            Console.WriteLine("\n--- 4. 模糊查询 具有甜味的水果 ---");
                        var sweetFruits = from f in fruitList
                                          where f.Taste.Contains("sweet")//where关键字就是增加数据筛选的条件，contains方法就是判断字符串是否包含某个子字符串
                                          select f;

            foreach (var f in sweetFruits)
            {
                Console.WriteLine($"名称: {f.Name}, 价格: {f.Price}");
            }


            Console.WriteLine("\n--- 5. 查询价格大于10的水果信息 ---");
            var expensiveFruits = from f in fruitList
                                  where f.Price > 10
                                  select f;

            foreach (var f in expensiveFruits)
            {
                Console.WriteLine($"名称: {f.Name}, 价格: {f.Price}");
            }


            Console.WriteLine("\n--- 6. 查询颜色为红色的水果信息 ---");
            var redFruits = from f in fruitList
                            where f.Color.Contains ( "red")
                            select f;

            foreach (var f in redFruits)
            {
                Console.WriteLine($"名称: {f.Name}, 价格: {f.Price}");
            }


            Console.WriteLine("\n--- 7. 查询价格在10到50之间的水果信息 ---");
            var midPricedFruits = from f in fruitList
                                  where f.Price >= 10 && f.Price <= 50
                                  select f;
            foreach (var item in midPricedFruits)
            {
                Console.WriteLine($"名称：{item.Name}, 价格：{item.Price}, 产地：{item.AddressID}，颜色：{item.Color}");
            }


            Console.WriteLine("\n---8. 查询价格最便宜的水果信息 ---");
            var cheapestFruits = from f in fruitList
                                 orderby f.Price ascending
                                 select f;
            var cheapestFruit = cheapestFruits.FirstOrDefault();
            if (cheapestFruit != null)
            {
                Console.WriteLine($"名称：{cheapestFruit.Name}, 价格：{cheapestFruit.Price}, 产地：{cheapestFruit.AddressID}，颜色：{cheapestFruit.Color}");
            }


            Console.WriteLine("\n--- 9. 分组查询 ,统计各种水果的颜色和数量 ---");
            var groupedFruits = from f in fruitList
                                group f by f.Color into colorGroup//group关键字就是将满足条件的数据进行分组，
                                                                  //by关键字就是指定分组的条件，into关键字就是将分组后的数据放入一个新列表中
                                select new { Color = colorGroup.Key, Fruits = colorGroup.ToList() };
            foreach (var item in groupedFruits)
            {
                Console.WriteLine($"颜色：{item.Color}");
                foreach (var fruit in item.Fruits)
                {
                    Console.WriteLine($"名称：{fruit.Name}, 价格：{fruit.Price}, 产地：{fruit.AddressID}");
                }
            }



            Console.WriteLine("\n--- 10. 用产地编号多数据源查询地区生产的 水果信息 （地区名称和水果名称）---");
            var fruitsByRegion = from f in fruitList
                                 join a in fruitaddress on f.AddressID equals a.AddressID//equals关键字就是判断连接条件是否满足
                                 select new { Region = a.AddressName, FruitName = f.Name };

            foreach (var item in fruitsByRegion)
            {
                Console.WriteLine($"地区：{item.Region}, 水果名称：{item.FruitName}");
            }



          /*  Console.WriteLine("\n--- 11. 按照水果编号联表查询的产地并按产地分组统计数量---");
            var data = from f in fruitList
                       select new {f.AddressID, f.Name,f.Price,f.Taste}; 
            var newData6 = from f in fruitList
                                        group f by f.AddressID into newadfruit
                                        select new {FruitAddress.Name}//怎么把地址编号直接转成地址名称*/

        }
    }
}
