using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CH07Demo01
{
    public class Program
    {
        static void Main(string[] args)
        {
            homework1();
            Console.ReadLine();
        }

        static void homework1()
        {

            //实例化一个汽车对象
            car Lexus = new car(2026, "JAPAN");
            car royral = new car(2025, "china mainland");

            //实例化一个卡车对象
            truck skny = new truck(2024, "TAIWAN");
            truck skyn = new truck(2024, "TAIWAN");
            //建立数组
            List<car> pp = new List<car>() { royral, Lexus };
            List<truck> hh = new List<truck>() { skny, skyn };
            // 简化写法，不用额外转一次
            foreach (truck item in hh)
            {
                Console.WriteLine($"我是卡车{item.id}我来自{item.address}");
            }
            foreach (car item in pp)
            {
                Console.WriteLine($"我是汽车{item.id}我来自{item.address}");
            }
        }

        static void homework2()
        {

            // 1. 创建SE员工，并添加工作项
            SE se = new SE(0011, "张三", 25, "男");
            se.WorkList.Add(new Job("用户登录模块开发", "完成登录接口开发与单元测试"));
            se.WorkList.Add(new Job("订单列表优化", "优化查询SQL，提升列表加载速度"));
            se.WorkList.Add(new Job("线上问题修复", "处理用户反馈的支付异常问题"));

            // 2. 创建PM员工
            PM pm = new PM(001, "李四", 30, "女");

            // 3. 调用DoWork()输出工作汇报
            Console.WriteLine(se.DoWork());
            Console.WriteLine("----------------------------------------");
            Console.WriteLine(pm.DoWork());

            Console.ReadKey();

        }

    }
    }
}
