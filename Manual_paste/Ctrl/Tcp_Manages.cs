using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Manual_paste
{
    internal class Tcp_Manages : IEventPublisher
    {


        // 创建 TcpClientManager 实例
        private TcpClientManager[] tcpManagers;
        // 实现事件
        public event Action<int, string> DataToSend;
        private readonly object _lock = new object();



        public Tcp_Manages()
        {
           
            
        }

        public bool Tcp_Client_Init(string host, int[] Ports, Action<int, string> updateUIAction)
        {
            int ret = 0; 
            // 初始化 TCP 客户端管理器列表
            tcpManagers = new TcpClientManager[Ports.Length];
            for (int i = 0; i < Ports.Length; i++)
            {
                tcpManagers[i] = new TcpClientManager(host, Ports[i],updateUIAction);
                
               
            }
            // 订阅 DataToSend 事件并指定事件处理回调函数
            DataToSend += OnDataToSend;
            return true;
        }
        public void TcpClient_Reconect(int id)
        {
            tcpManagers[id].Reconnect();

        }
        public void Tcp_Client_Send(int num, string msg)
        {
            System.Threading.Thread.Sleep(20);
            if (tcpManagers != null && tcpManagers.Length > num && tcpManagers[num] != null)
            {
                lock (_lock)
                {
                    tcpManagers[num].SendData(msg);
                }
            }
            else
            {
                Console.WriteLine("Invalid manager number or manager is null");
            }
        }
        public void Tcp_Client_AllClose()
        {
            if (tcpManagers != null)
            {
                foreach (TcpClientManager manager in tcpManagers)
                {
                    if (manager != null)
                    {
                        manager.Disconnect();
                    }
                }
            }
        }
        // 事件处理回调函数
        private void OnDataToSend(int num, string msg)
        {
            
            Tcp_Client_Send(num, msg);
        }
        // 触发事件的方法
        public void RaiseDataToSendEvent(int num, string msg)
        {
            DataToSend?.Invoke(num, msg);
        }

    }
}
