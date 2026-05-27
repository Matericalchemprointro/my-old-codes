#全栈开发需求：现代应用往往需要多种技术栈。比如用 C# 做高性能后端，用 Python 做数据处理，用 JS 做网页。
# 这是一个单行注释，必须用 # 开头
#有的编程语言要求必须提前将所有源代码一次性转换成二进制指令，也就是生成一个可执行程序（Windows 下的 .exe），
"""
比如C语言、C++、Golang、Pascal（Delphi）、汇编等，这种编程语言称为编译型语言，使用的转换工具称为编译器。
Guido 在开发 Python 时，不仅为其添加了很多 ABC 没有的功能，还为其设计了各种丰富而强大的库，利用这些 Python 库，
程序员可以把使用其它语言制作的各种模块（尤其是C语言和 C++）很轻松地联结在一起，因此 Python 又常被称为“胶水”语言。
"""
#有的编程语言可以一边执行一边转换，需要哪些源代码就转换哪些源代码，不会生成可执行程序，
#比如 Python、JavaScript、PHP、Shell、MATLAB 等，这种编程语言称为解释型语言，使用的转换工具称为解释器。
print("Hello, Python!")  # 这里的注释也是用 #

# 多行注释通常用三引号包裹（这叫 Docstring，用于说明函数或模块）
"""
这是一个多行注释区域。
你可以写很多行文字。
Python 解释器会忽略这部分内容，除非在函数定义中。
"""

def say_hello(name):
    # 函数内部的注释也用 #
    message = f"你好, {name}!"
    return message

if __name__ == "__main__":
    result = say_hello("世界")
    print(result)
    # ==========================================
# 这是一个超简单的 Python 练习程序
# 目标：让你熟悉 # 注释 和 缩进
# ==========================================

# 1. 定义一个简单的函数（function）
def say_hello(name):
    # 注意：这里必须用缩进（Tab 或 4个空格）
    # 否则 Python 会报错！
    message = f"你好, {name}! 欢迎来到 Python 世界!"
    return message

# 2. 定义另一个函数
def calculate_sum(a, b):
    result = a + b
    return result

# 3. 主程序入口
if __name__ == "__main__":
    print("--- 开始运行 ---")
    
    # 调用函数
    greeting = say_hello("同学")
    print(greeting)
    
    # 计算加法
    num1 = 10
    num2 = 20
    total = calculate_sum(num1, num2)
    print(f"{num1} + {num2} = {total}")
    
    print("--- 运行结束 ---")
    input("按回车键退出...") # 防止窗口一闪而过