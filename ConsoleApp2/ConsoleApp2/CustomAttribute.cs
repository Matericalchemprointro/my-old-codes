using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    /// <summary>
    /// 这个叫自定义特性，特性它也是一个类,在语法上它是一个特性，但是没有一个功能，在主页面调用提示的时候也是只显示一个custom的提示
    /// </summary>

    [AttributeUsage(AttributeTargets.Method|AttributeTargets.Class,AllowMultiple =true)]
    
    //这是特性的标签，本身点进去是一个构造函数，后面的单词叫做特性的目标是罗列一个枚举的值，当然也可以用或者号进行多选如上所是

    //但是用一个东西的上面是默认不能写多个这个带中括号玩意的，但可以在后面的逗号一个Allowmultiple = true就可以解决这个问题

    //这个就是在调用它的构造函数，所以必须要深刻而不是抽象的理解，类，构造函数，属性和方法都是要理解它的具体作用的

    //如果没有写上面这一行的Method就可以修饰任何的参数，这个Targets是目标枚举值，把鼠标放在上面会有一个64，现在写了就是只允许修饰方法
    public class CustomAttribute:Attribute//必须要继承一个特性的父类才不会再调用的时候报错，如果不小心给写错了一个字母也会因为找不到报错
    {
        public CustomAttribute()
        {

        }

        public CustomAttribute(string name) { }
        public CustomAttribute(string name, string value) { }
    }
}
