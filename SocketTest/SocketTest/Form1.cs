using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Net;
using System.Net.Sockets;


namespace SocketTest
{
    public partial class FrmMain : Form
    {
        Socket serverSocket;
        Socket clientSocket;
        MsgManager MG = new MsgManager();
        public FrmMain()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 开启服务
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnStartServer_Click(object sender, EventArgs e)
        {
            try
            {
                // 创建Socket对象
                serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                // 绑定IP和端口
                IPAddress ip = IPAddress.Parse(lblServerIP.Text.Split('：')[1]);
                int port = int.Parse(lblPort.Text.Split('：')[1]);
                serverSocket.Bind(new IPEndPoint(ip, port));
                // 开始监听
                serverSocket.Listen(10);
                //禁用按钮
                btnStartServer.Enabled = false;
                MessageBox.Show("Server started!", "Start Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Task.Run(() =>
                {
                    while (true)
                    {
                        // 接受客户端连接
                        clientSocket = serverSocket.Accept();
                        // 显示连接信息
                        Invoke(new Action(() =>
                        {
                            lblServerIP.Text = $"服务器IP地址：{((IPEndPoint)clientSocket.RemoteEndPoint).Address}";
                            lblPort.Text = $"端口：{((IPEndPoint)clientSocket.RemoteEndPoint).Port}";
                        }));
                        // 接收消息
                        Task.Run(() =>
                        {
                            while (true)
                            {
                                try
                                {
                                    byte[] buffer = new byte[1024];
                                    int length = clientSocket.Receive(buffer);
                                    if (length > 0)
                                    {
                                        string msg = Encoding.UTF8.GetString(buffer, 0, length);
                                        MG.AddMsg($"接收消息：{msg}");
                                        Invoke(new Action(() =>
                                        {
                                            ListViewItem lv = new ListViewItem($"接收消息：{msg}");
                                            lvMsg.Items.Add(lv);
                                        }));
                                    }
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message);
                                    break;
                                }

                            }
                        });
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            try
            {
                // 加载XML
                XDocument doc = XDocument.Load("ServerConfig.xml");

                // 获取IP
                string ip = doc.Root.Element("IP").Value;

                // 获取端口
                string port = doc.Root.Element("Port").Value;

                // 显示到界面
                lblServerIP.Text = ip;
                lblPort.Text = port;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// 被占用的命名，建立连接
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCon_Click(object sender, EventArgs e)
        {
            clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPAddress iPAddress = IPAddress.Parse(lblServerIP.Text.Split('：')[1]);
            int port = int.Parse(lblPort.Text.Split('：')[1]);
            try
            {
                clientSocket.Connect(new IPEndPoint(iPAddress, port));
                MessageBox.Show("Connected to server!", "Connection Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        /// <summary>
        /// 发送按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                if (clientSocket != null && clientSocket.Connected)
                {
                    string msg = rtxtSendMsg.Text.Trim();
                    byte[] data = Encoding.UTF8.GetBytes(msg);
                    clientSocket.Send(data);
                    MG.AddMsg($"发送消息：{msg}");
                    rtxtSendMsg.Clear();
                }
                else
                {
                    MessageBox.Show("Please connect First！", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        /// <summary>
        /// 查看消息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnQuery_Click(object sender, EventArgs e)
        {
            try
            {
                lvMsg.Items.Clear();

                // 输入框内容
                string keyword = txtSearch.Text;

                // 如果为空
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    foreach (string item in MG.list_msg)
                    {
                        ListViewItem lv = new ListViewItem(item);
                        lvMsg.Items.Add(lv);
                    }
                }
                else
                {
                    // Linq模糊查询
                    var result = MG.list_msg
                        .Where(s => s.Contains(keyword))
                        .ToList();

                    foreach (string item in result)
                    {
                        ListViewItem lv = new ListViewItem(item);
                        lvMsg.Items.Add(lv);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
