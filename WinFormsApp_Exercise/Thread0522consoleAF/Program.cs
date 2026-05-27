using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;

namespace Thread0522consoleAF
{
    internal class Program
    {
        //先在class类中定义一个厕所门锁模拟一个线程锁对象
        private static readonly object objLock = new object();
        //传送带 电机的状态，true是高速运作，false是停止
        private static bool isMotorRunning = true;
        static void Main(string[] args)
        {
            Fun6();
            Console.WriteLine("主线程继续执行...");
            Console.ReadLine();
        }
        static void fun1()
        {
            Console.WriteLine("fun1 开始执行...");
            // 模拟一个耗时操作
            Thread t = new Thread(() =>
            {
                Console.WriteLine("fun1 内部线程开始执行...");
                System.Threading.Thread.Sleep(3000);
                Console.WriteLine("fun1 内部线程执行完毕!");
            });
            t.Start();

            //task
            Task.Run(() =>
            {
                Console.WriteLine("fun1 内部 Task 开始执行...");
                System.Threading.Thread.Sleep(1000);
                Console.WriteLine("fun1 内部 Task 执行完毕!");
            });
            t.Join(); // 等待线程 t 执行完毕
            System.Threading.Thread.Sleep(2000);
            Console.WriteLine("fun1 执行完毕!");


        }

        static void fun2()
        {
            //线程池就像招聘员工一样，设置最小线程数就像告诉招聘员工至少要有多少人，而设置最大线程数就像告诉招聘员工最多只能有多少人。
            //这样可以确保在工作负载较轻时不会创建过多的线程，而在工作负载较重时也不会因为线程过多而导致系统资源耗尽。

            ThreadPool.SetMinThreads(1,1);// 设置最小线程数为 1,括号两个数字分别是工作线程和 IO 线程的数量

            ThreadPool.SetMaxThreads(5,5);//工作线程是处理 CPU 密集型任务的线程，IO 线程是处理 IO 密集型任务的线程。

            for (int i = 0; i < 10; i++)// 循环创建 10 个任务,通过设置最小和最大线程数，可以控制线程池的行为，以适应不同类型的工作负载。
            {
                int nums = i;// 这里需要一个局部变量来捕获当前的循环变量，否则在任务执行时可能会访问到修改后的循环变量，导致输出结果不正确。
                Task.Run(() =>
                {
                    Console.WriteLine($"Task {nums} 开始执行...");
                    System.Threading.Thread.Sleep(1000);//中途休息一秒。停顿一下，假装真有工作要做。
                    Console.WriteLine($"Task {nums} 执行完毕!");
                });
                Task.Run( () => Work(nums));
            }

        }

        static void fun3()
        {
            //线程池中最小活动线程
            ThreadPool.SetMinThreads(1, 1);
            //线程池中最大的活动线程
            ThreadPool.SetMaxThreads(5,5);
            //num是初始化的任务数量
            const int num = 10;
            for (int i = 0; i < num; i++)
            {
                ThreadPool.QueueUserWorkItem(new WaitCallback(test),i.ToString());
            }
            Console.WriteLine( "主线程执行完成");
            Console.WriteLine("主线程执行结束");



        }

        static async void fun4()
        {
            Console.WriteLine("===黑灯工厂之安全多线程控制系统启动===");
            //安全光栅守护线程采用Task.run配合内部防占满CPU的Sleep休眠机制
            Task.Run(() =>
            {
                while (true)
                {
                    Thread.Sleep(5000);//五秒机械臂都还能没拿到物体，该不会出事了吧
                    lock (objLock)
                    {
                        if (isMotorRunning)
                        {
                            Console.WriteLine("检测到工人把手深入危险区域");//模拟
                            isMotorRunning = false;
                        }

                    }
                }
            });//lambda方式的东西都要带上这个，毕竟人家是一个方法
            while (true)
            {
                lock (objLock)
                {
                    if (isMotorRunning)
                    {
                        Console.WriteLine("传送带运行中速度1000nm每秒");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;//获取控制台的颜色为红色？就是字体变红了
                        Console.WriteLine("停机状态，机械臂被阻塞，等待安全员复位");
                        Console.ResetColor();//恢复颜色的代码？就是控制台输出的字体变回白色

                        //安全员来了
                        Thread.Sleep(2000);
                        isMotorRunning = true;
                        Console.WriteLine("危险接触，安全员帮忙复位了");
                    }
                }
                //这个极其重要，工业防死循环犯错的死穴！每次循环必须让它休息200毫秒，负责电脑CPU百分之一百会卡死
                //这就是老师今天讲课说的休眠阻塞别让他疯狂空转下一步的现代用法
                await Task.Delay(1000);//await是异步等待的意思，Task.Delay(1000)表示等待1000毫秒（即1秒），
                                       //在这段时间内，当前线程可以继续执行其他任务，而不会被阻塞。这种方式可以提高程序的响应性和效率，
                                       //特别是在需要等待某些操作完成时，而不想让整个线程停下来等待的情况下非常有用。
            }
        }

        public static async void Fun5()
        {
            /*Console.WriteLine("\n=== Fun5: TCP 现代 Socket 异步通信实验 ===");

            // 工业标准：定义本地回环 IP 地址 (127.0.0.1 代表我自己的电脑) 和 端口号
            IPAddress localIp = IPAddress.Parse("127.0.0.1");
            int port = 2026; // 设定一个没人占用的电话分机号

            // 📞 【第一步：创建服务器 Server】—— 相当于工厂里的总控机，负责死守和听电话
            TcpListener server = new TcpListener(localIp, port);
            server.Start();
            Console.WriteLine("[Server] 工业中控服务器已开启，正在 2026 端口死守监听设备连接...");

            // 🚀 开辟一个异步任务去扮演服务器的“接线员”，防止主线程卡死
            _ = Task.Run(async () =>
            {
                // 等待设备打电话进来 (如果没有设备连，代码会乖乖地停在这里，不占 CPU)
                using TcpClient remoteDevice = await server.AcceptTcpClientAsync();
                Console.WriteLine("[Server] 成功捕获到一个远端机械设备的连接请求！");

                using NetworkStream stream = remoteDevice.GetStream();
                byte[] buffer = new byte[1024];

                // 默默坐在那里，等设备发指令过来 (Read 会阻塞直到有数据)
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                string receivedCmd = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                Console.WriteLine($"[Server] 收到设备发来的核心指令: 【{receivedCmd}】");

                // 根据指令做逻辑推理：如果是触发拍照，就回发 OK
                if (receivedCmd == "TRIGGER_CAMERA_A")
                {
                    byte[] responseBytes = Encoding.UTF8.GetBytes("CAMERA_OK_1440x900");
                    await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
                    Console.WriteLine("[Server] 视觉处理完成，已将像素坐标与OK信号回传给设备。");
                }
            });

            // 📱 【第二步：创建客户端 Client】—— 相当于产线上的激光机、或者你要控的工业相机
            await Task.Delay(500); // 稍微歇 0.5 秒，让服务器先站稳脚跟
            Console.WriteLine("[Client] 工业相机开始拨打中控服务器的电话...");

            using TcpClient client = new TcpClient();
            await client.ConnectAsync(localIp, port); // 打电话建立连接（三次握手底层自动完成）

            using NetworkStream clientStream = client.GetStream();

            // 准备发送商业数据指令给主控
            string sendCmd = "TRIGGER_CAMERA_A";
            byte[] sendBytes = Encoding.UTF8.GetBytes(sendCmd);

            Console.WriteLine($"[Client] 正在通过网口发送指令: {sendCmd}");
            await clientStream.WriteAsync(sendBytes, 0, sendBytes.Length); // 顺着网线发出去

            // 客户端在原地等服务器回话
            byte[] clientBuffer = new byte[1024];
            int clientReadBytes = await clientStream.ReadAsync(clientBuffer, 0, clientBuffer.Length);
            string serverResponse = Encoding.UTF8.GetString(clientBuffer, 0, clientReadBytes);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[Client] 最终大捷！收到中控回传的最终视觉数据: {serverResponse}");
            Console.ResetColor();

            // 试验结束，关闭电话服务器
            server.Stop();
            Console.WriteLine("=== Fun5 实验安全结束，所有硬件网口资源已自动 using 释放 ===\n");*/
        }

        static void Fun6()
        {
            //1.创建服务端Socket
            Socket serverSockekt = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            //2.绑定IP和端口
            IPEndPoint point = new IPEndPoint(IPAddress.Parse("10.168.1.167"), 5555);
            serverSockekt.Bind(point);

            //3.启动监听(设置最大监听数量)
            serverSockekt.Listen(100);
            Console.WriteLine("服务端已启动，正在监听客户端....");

            //4.等待客户端连接
            while (true)
            {
                //客户端
                Socket clientSocket = serverSockekt.Accept();

                //为指定客户端开辟一个线程接收消息
                new Thread(new ParameterizedThreadStart(Receive)).Start(clientSocket);
            }
        }

        static void Fun7()
        {
            //1.Socket
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            //2.连接到服务器(Ip地址和端口号要和服务器保持一致)
            IPAddress ip = IPAddress.Parse("10.168.1.167");
            IPEndPoint point = new IPEndPoint(ip, 5555);

            try
            {
                socket.Connect(point);
                Console.WriteLine("连接成功，请输入要发送的消息！");

                //3.发送消息
                Send(socket);
            }
            catch (Exception)
            {
                Console.WriteLine("服务端未启动");

            }

            Console.ReadKey();
        }

        static void Send(Socket socket)
        {
            while (true)
            {
                string msg = Console.ReadLine();
                socket.Send(Encoding.UTF8.GetBytes(msg));
            }
        }
        
        public static void Work(int num)
        {
            int tid = Thread.CurrentThread.ManagedThreadId;// 获取当前线程的 ID
            Console.WriteLine($"Work {num} 开始执行... (线程 ID: {tid})");
            System.Threading.Thread.Sleep(1000);
            Console.WriteLine($"Work {num} 执行完毕!");
        }
        public static void test (object obj)
        {
            Console.WriteLine($"{DateTime.Now.ToString()}:第{ obj.ToString()}个线程");
        }
        static void Receive(object obj)
        {
            Socket socket = (Socket)obj;

            //客户端终结点
            IPEndPoint clientPoint = socket.RemoteEndPoint as IPEndPoint;
            string ip = clientPoint.Address.ToString();

            byte[] b = new byte[1024];


            while (true)
            {
                int length = socket.Receive(b);
                if (length == -1) continue;

                string str = Encoding.UTF8.GetString(b, 0, length);

                Console.WriteLine(string.Format("{0}:{1}", ip, str));
            }
        }


    } }
