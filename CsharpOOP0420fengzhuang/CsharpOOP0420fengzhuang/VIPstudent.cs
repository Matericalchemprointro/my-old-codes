using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpOOP0420fengzhuang
{
    /// <summary>
    /// 创建一个VIPstudent类，继承自student类，
    /// 在定义什么是子类和父类的时候，不能只看名字像不像，而是要看行为是否一致，逻辑是否相通
    /// 使用三层过滤法，第一层最核心的判断标准，“是什么，有什么”
    /// 心法：如果你能把句子改成 “XXX 是一种 YYY”，才考虑继承。如果改成 “XXX 拥有一个 YYY”，请用组合。
    /// 第二层是大项目的生死线，子类对象是否能替换父类，运行结果不会发生改变（）
    /// 如果子类加入后，导致原本依赖父类的代码（比如数据库查询、列表排序、API 接口）出现奇怪的行为或报错，
    /// 千万不要强行继承。这时候应该考虑接口 (Interface) 或者 组合。
    /// 第三层是在DIP 原则 (依赖倒置) & 接口隔离在巨型系统中，往往不需要“具体的子类”，而是需要“抽象的契约”。
    /// 当你的需求是：“不管它是学生、老师还是管理员，只要它能‘登录’就行”，这种可以考虑接口interface 或者抽象类abstract class。
    /// 比如说学生用户老师都是人，全部class一遍Person 类会变得极其臃肿，里面塞满了所有人的属性。
    /// 使用protected internal修饰符来定义一个属性，这个属性只能在同一个程序集里面的子类中访问
    /// 如果多个类共享行为（能做什么），用接口。如果多个类共享状态（有什么数据）和默认行为，用基类继承。
    /// </summary>
    internal class VIPstudent : student
    {
        // 子类：VIPStudent.cs

        public string PrivilegeLevel { get; set; } // 新增属性,如果没有getset就是字段默认私有的

        // 重写父类方法
        /// <summary>
        /// 对着这里这个override按住F12点击可以跳转到父类的Study方法
        /// </summary>
        public override void Study()//看能否访问父类成员，以及是否有子类特有功能
        {
            Console.WriteLine($"{Name}(VIP:{PrivilegeLevel})正在高级课程学习中...");
        }

        // 子类特有方法
        public void AccessLibrary()
        {
            Console.WriteLine($"VIP学生{PrivilegeLevel}可以访问图书馆...");
        }
        }

        
    
}
