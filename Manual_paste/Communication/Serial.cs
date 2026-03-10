using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;

namespace Manual_paste
{
    internal class Serial
    {

            private Dictionary<string, SerialPort> _serialPorts = new Dictionary<string, SerialPort>();
            private Dictionary<string, Thread> _receiveThreads = new Dictionary<string, Thread>();
            private Dictionary<string, CircularBuffer> _receiveBuffers = new Dictionary<string, CircularBuffer>();

            // 定义环形缓冲区类
            private class CircularBuffer
            {
                private byte[] _buffer;
                private int _head;
                private int _tail;
                private int _size;

                public CircularBuffer(int capacity)
                {
                    _buffer = new byte[capacity];
                    _head = 0;
                    _tail = 0;
                    _size = 0;
                }

                public bool IsFull()
                {
                    return _size == _buffer.Length;
                }

                public bool IsEmpty()
                {
                    return _size == 0;
                }

                public void Write(byte[] data)
                {
                    if (IsFull())
                    {
                        throw new InvalidOperationException("环形缓冲区已满");
                    }

                    int length = data.Length;
                    int spaceToEnd = _buffer.Length - _tail;

                    if (spaceToEnd >= length)
                    {
                        // 如果有足够的空间直到缓冲区末尾
                        Array.Copy(data, 0, _buffer, _tail, length);
                    }
                    else
                    {
                        // 如果需要绕到缓冲区开头
                        Array.Copy(data, 0, _buffer, _tail, spaceToEnd);
                        Array.Copy(data, spaceToEnd, _buffer, 0, length - spaceToEnd);
                    }

                    _tail = (_tail + length) % _buffer.Length;
                    _size += length;
                }

                public byte[] Read(int length)
                {
                    if (IsEmpty() || length > _size)
                    {
                        throw new InvalidOperationException("环形缓冲区为空或读取长度超过可用数据");
                    }

                    byte[] result = new byte[length];
                    int spaceToEnd = _buffer.Length - _head;

                    if (spaceToEnd >= length)
                    {
                        // 如果有足够的空间直到缓冲区末尾
                        Array.Copy(_buffer, _head, result, 0, length);
                    }
                    else
                    {
                        // 如果需要绕到缓冲区开头
                        Array.Copy(_buffer, _head, result, 0, spaceToEnd);
                        Array.Copy(_buffer, 0, result, spaceToEnd, length - spaceToEnd);
                    }

                    _head = (_head + length) % _buffer.Length;
                    _size -= length;

                    return result;
                }

                public int Capacity => _buffer.Length;
                public int Count => _size;
            }

            // 添加串口
            public void AddSerialPort(string portName, int baudRate)
            {
                if (!_serialPorts.ContainsKey(portName))
                {
                    SerialPort serialPort = new SerialPort(portName, baudRate)
                    {
                        ReadTimeout = 500,
                        WriteTimeout = 500
                    };
                    _serialPorts[portName] = serialPort;

                    // 初始化环形缓冲区
                    _receiveBuffers[portName] = new CircularBuffer(1024); // 1KB 缓冲区

                    // 启动接收线程
                    Thread thread = new Thread(() => ReceiveData(portName));
                    _receiveThreads[portName] = thread;
                    thread.Start();
                }
            }

            // 移除串口
            public void RemoveSerialPort(string portName)
            {
                if (_serialPorts.ContainsKey(portName))
                {
                    _serialPorts[portName].Close();
                    _serialPorts.Remove(portName);

                    // 停止接收线程
                    _receiveThreads[portName].Abort();
                    _receiveThreads.Remove(portName);

                    // 移除环形缓冲区
                    _receiveBuffers.Remove(portName);
                }
            }

            // 发送数据到指定串口
            public void SendData(string portName, string data)
            {
                if (_serialPorts.ContainsKey(portName) && _serialPorts[portName].IsOpen)
                {
                    _serialPorts[portName].Write(data);
                }
                else
                {
                    throw new Exception($"串口 {portName} 未打开或不存在");
                }
            }

            // 接收数据
            private void ReceiveData(string portName)
            {
                if (!_serialPorts.ContainsKey(portName))
                {
                    return;
                }

                SerialPort serialPort = _serialPorts[portName];
                serialPort.Open();

                while (true)
                {
                    try
                    {
                        if (serialPort.BytesToRead > 0)
                        {
                            byte[] data = new byte[serialPort.BytesToRead];
                            serialPort.Read(data, 0, data.Length);
                            _receiveBuffers[portName].Write(data);

                            // 处理接收到的数据（这里只是简单地取出来显示，可以根据需要修改）
                            while (_receiveBuffers[portName].Count > 0)
                            {
                                byte[] bufferData = _receiveBuffers[portName].Read(_receiveBuffers[portName].Count);
                                string receivedString = Encoding.ASCII.GetString(bufferData);
                                Console.WriteLine($"从 {portName} 接收到数据: {receivedString}");
                            }
                        }
                    }
                    catch (TimeoutException)
                    {
                        // 忽略超时异常，继续监听
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"串口 {portName} 出现错误: {ex.Message}");
                        break;
                    }
                }

                serialPort.Close();
            }
        
    }
}
