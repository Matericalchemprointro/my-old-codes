using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Schema;
namespace socket523TCP
{
    public partial class Form1 : Form
    {

        // 将 Socket 定义为类成员，方便多个按钮共享
        private Socket serverSocket;
        private Socket clientSocket;
        private Thread receiveThread;
        private bool isListening = false; // 标记服务端是否正在运行
        public Form1()
        {
            InitializeComponent();
            // 允许跨线程访问 UI 控件（防止多线程接收数据更新文本框时报错）
            CheckForIllegalCrossThreadCalls = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. 创建 Socket 对象 (IPv4, UDP)
                Socket client = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                IPAddress ip = IPAddress.Parse("192.168.104.103");
                // 3. 将文本框字符串转换为字节数组
                // 关键改动：网络调试助手在 Windows 下默认通常是 GB2312/GBK
                // 如果调试助手支持设为 UTF-8，可以用 Encoding.UTF8；如果不行，请改用 Default 或 GetEncoding("GB2312")
                byte[] buffer = Encoding.Default.GetBytes(richTextBox1.Text);
                // 4. 创建远程目标终节点 (调试工具监听的 IP 和端口)
                // 截图里的工具监听的是 0.0.0.0:[1234]，说明它在监听本地所有网卡的 1234 端口
                // 发送给本机可以直接用 127.0.0.1，或者明确指定本机的局域网 IP (如 192.168.104.103)
                //动态获取：IPAddress ip2 ;IPAddress[] ips = Dns.GetHostAddresses(Dns.GetHostName());
                /*高版本才有的方法三： IPAddress []iPs = Dns.GetHostAddresses(Dns.GetHostName());
                IPAddress ip;
                foreach (var item in iPs)
                {
                    if (item.AddressFamily == AddressFamily.InterNetwork)
                    {
                        ip = item;
                    }
                }*/
                //foreach(var item in ips){if(item.AddressFamily == AddressFamily.InterNetwork) 判断为IPv4 {ip2 = item}}
                string remoteIp = "192.168.104.103";
                int remotePort = 1234;
                IPEndPoint remoteEp = new IPEndPoint(IPAddress.Parse(remoteIp), remotePort);
                // 5. 发送数据
                client.SendTo(buffer, remoteEp);
                // 6. 释放资源 (UDP 发完即可关闭，或者把 client 提升为全局变量)
                client.Close();
                 MessageBox.Show("发送成功！");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"发送失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 客户端启动服务
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click(object sender, EventArgs e)
        {
            // 创建 Socket 对象 (IPv4, UDP)，低版本必须要这样写
            Socket server = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            //
            EndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
            int port = 8578;
            IPAddress []iPs = Dns.GetHostAddresses(Dns.GetHostName());
            IPAddress ip;
            byte[] buffer = new byte[1024];
            foreach (var item in iPs)
            {
                if (item.AddressFamily == AddressFamily.InterNetwork)
                {
                    ip = item;
                    while (true)
                    {
                        int length = server.ReceiveFrom(buffer, ref remoteEP);
                        string msg = Encoding.UTF8.GetString(buffer, 0, length);
                        Invoke(new Action(() =>
                        {
                            richTextBox2.AppendText($"收到来自于{remoteEP.ToString()}发送的信息{msg}\r\n");
                        }));
                    }
                    

                }
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                // 如果 clientSocket 还没创建，则初始化它
                if (clientSocket == null)
                {
                    clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                    // 客户端本地端口设为 4321（或者让系统自动分配，这里用 4321）
                    clientSocket.Bind(new IPEndPoint(IPAddress.Any,857857));
                }

                // 获取左边文本框（客户端输入框）的内容
                string txtToSend = richTextBox2.Text;
                if (string.IsNullOrEmpty(txtToSend))
                {
                    MessageBox.Show("请输入要发送的内容！");
                    return;
                }

                // 关键点：使用系统默认编码（GB2312），防止调试工具收到乱码
                byte[] buffer = Encoding.Default.GetBytes(txtToSend);

                // 远程目标配置：发给谁？
                // 现实开发中，这里应该读取界面上的 IP 和端口文本框。如果没有，这里默认发给本地服务端
                string remoteIp = "192.168.104.121";
                int remotePort = 857857; // 对应服务端监听的端口
                IPEndPoint remoteEp = new IPEndPoint(IPAddress.Parse(remoteIp), remotePort);

                // 发送
                clientSocket.SendTo(buffer, remoteEp);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"发送失败: {ex.Message}");
            }
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }
    }
}
