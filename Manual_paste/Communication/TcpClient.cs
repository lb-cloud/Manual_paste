using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace Manual_paste
{
    public class TcpClientManager
    {
       
        // TCP 客户端实例
        private TcpClient client;

        // 当前使用的端口号
        private int currentPort;
        // 定义远程主机地址
        private string RemoteHost;

        // 网络流
        private NetworkStream stream;

        // 接收数据的线程
        private Thread receiveThread;
        // UI 更新委托，现在接受端口号和数据
        private Action<int, string> updateUI;
        //数据处理函数
        private Parse parse;
        private volatile bool _shouldStop = false;
        // 锁对象
        private readonly object _lock = new object();
        public TcpClientManager(string host, int port, Action<int, string> updateUIAction)
        {
            parse = new Parse();
            currentPort = port;
            RemoteHost = host;
            updateUI = updateUIAction;
            Connect();
        }

        // 连接到指定的端口号
        public void Connect()
        {
           
            try
            {
                client = new TcpClient(RemoteHost, currentPort);
                Console.WriteLine($"成功连接到 {RemoteHost}:{currentPort}");
                updateUI((currentPort), $"成功连接到 {RemoteHost}:{currentPort}");
                stream = client.GetStream();

                if (stream != null)
                {

                    // 启动接收线程
                    receiveThread = new Thread(ReceiveLoop);
                    receiveThread.Start();
                    Console.WriteLine("接收线程启动成功");
                }
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"连接到 {RemoteHost}:{currentPort} 时出错: {ex.Message}");
                updateUI((currentPort), $"连接到 {RemoteHost}:{currentPort} 时出错: {ex.Message}");

            }
           
        }
        public void Reconnect()
        {

            try
            {

                if (client != null && client.Connected)
                {
                    updateUI((currentPort), $"已经连接 {RemoteHost}:{currentPort}");

                }
                else
                {
                
                    // 等待一段时间再重新连接
                    Thread.Sleep(1000); // 等待1秒

                    // 重新连接
                    Connect();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"重新连接时出错: {ex.Message}");
            }
        }

        // 发送数据
        public void SendData(string hexString)
        {
            if (client != null && client.Connected && !_shouldStop)
            {
                try
                {
                  
                        byte[] dataBytes = HexStringToByteArray(hexString);

                        stream.Write(dataBytes, 0, dataBytes.Length);

                        Console.WriteLine($"数据发送成功到端口 {currentPort}");
                    
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"发送数据时出错: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("TCP 客户端未连接");
            }
        }

        //将16进制字符串转换为字节数组
        public byte[] HexStringToByteArray(string hex)
        {
            //if (hex.Length % 2 != 0)
            //{
            //    hex += "0";
            //}
            // 移除所有空格
            hex = hex.Replace(" ", "");
            int numberChars = hex.Length;
            byte[] bytes = new byte[numberChars / 2];
            for (int i = 0; i < numberChars; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            }
            return bytes;
        }

        // 接收数据的循环
        private void ReceiveLoop()
        {
            while (client != null && client.Connected)
            {
                while (!_shouldStop)
                {
                    try
                    {
                        byte[] buffer = new byte[32];
                        int bytesRead = 0;
                        lock (_lock)
                        {
                            bytesRead = stream.Read(buffer, 0, buffer.Length);
                        }
                        if (bytesRead > 0)
                        {
                            //string response = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                            //Console.WriteLine($"从端口 {currentPort} 收到: {response}");
                            string hexString = BitConverter.ToString(buffer, 0, bytesRead).Replace("-", "");
                            Console.WriteLine($"从端口 {currentPort} 收到的16进制数据: {hexString}");
                            // 使用 if 语句来处理不同的端口
                            for (int i = 0; i < Definition.Ports.Length; i++)
                            {
                                if (currentPort == Definition.Ports[i].PortNumber)
                                {
                                    // 根据端口号执行不同的逻辑
                                    switch (i)
                                    {
                                        case 0:
                                            // 处理 port0 的逻辑
                                            //if (updateUI != null)
                                            //{
                                            //    updateUI(0, hexString);
                                            //}
                                            parse.ParseModbusInputStatus0(buffer, bytesRead);
                                            break;
                                        case 1:
                                            // 处理 port1 的逻辑
                                            //parse.ParseModbusInputStatus(buffer,bytesRead);

                                            break;
                                        case 2:
                                            // 处理 port2 的逻辑
                                            //压力传感器
                                            if (updateUI != null)
                                            {
                                                updateUI(2, parse.ParseModbusInputStatus2(buffer, bytesRead).ToString());
                                            }
                                            ;
                                            break;
                                        case 3:
                                            // 处理 port3 的逻辑
                                            //加热
                                            if (updateUI != null)
                                            {
                                                updateUI(3, parse.ParseTemp(buffer, bytesRead).ToString());
                                            }
                                            break;
                                        case 4:
                                            // 处理 port4 的逻辑
                                            if (updateUI != null)
                                            {

                                                updateUI(4, parse.ParseMotorPosition(buffer, bytesRead).ToString());
                                            }

                                            break;
                                        case 5:
                                            // 处理 port5 的逻辑
                                            break;
                                        case 6:
                                            break;
                                    }
                                    break;
                                }
                            }
                        }
                    }
                    catch (ThreadInterruptedException)
                    {
                        Console.WriteLine("接收线程被中断");
                        break;
                    }
                    catch (SocketException ex) when (ex.SocketErrorCode == SocketError.Interrupted)
                    {
                        Console.WriteLine("接收操作被中断");
                        break;
                    }
                    catch (IOException ex) when (ex.InnerException is SocketException se && se.SocketErrorCode == SocketError.Interrupted)
                    {
                        Console.WriteLine("接收操作被中断");
                        break;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"接收数据时出错1: {ex.Message}");
                        break;
                    }
                }
            }
        }

        // 断开连接
        public void Disconnect()
        {
            if (client != null)
            {
                try
                {
                    
                    _shouldStop = true; // 设置标志来停止receiveThread
                   
                    client.Close();
                    
                    Console.WriteLine($"已断开与 {RemoteHost}:{currentPort} 的连接");
                    if (receiveThread != null && receiveThread.IsAlive)
                    {

                        receiveThread.Join();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"断开连接时出错: {ex.Message}");
                }
                finally
                {
                    // 确保资源被正确释放
                    client = null;
                    receiveThread = null;
                    _shouldStop = false;
                }
            }
        }

        public int CurrentPort
        {
            get { return currentPort; }
        }
    }
}
