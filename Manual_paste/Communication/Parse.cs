
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Manual_paste
{
    internal class Parse
    {
        private static  object _lock = new object();
        public void ProcessData(byte[] data, int bytesRead)
        {
            for (int i = 0; i < bytesRead; i++)
            {
                byte b = data[i];
                for (int bitIndex = 0; bitIndex < 8; bitIndex++)
                {
                    // 使用位移和按位与操作来检查每一位
                    bool isBitSet = (b & (1 << bitIndex)) != 0;

                    if (isBitSet)
                    {
                        Console.WriteLine($"字节索引 {i} 的位索引 {bitIndex} 是有效的");
                    }
                    else
                    {
                        Console.WriteLine($"字节索引 {i} 的位索引 {bitIndex} 是无效的");
                    }
                }
            }
        }
        public void ProcessData2(byte[] data, int bytesRead)
        {
           
            string bitData = ConvertBytesToBit(data, bytesRead);
            // 输出或进一步处理转换后的二进制字符串
            Console.WriteLine($"接收到的BIT数据: {bitData}");

            // 根据实际需求添加更多解析逻辑
        }
        public void ParseModbusInputStatus0(byte[] receivedFrame, int bytesRead)
        {
            // 检查是否为Modbus输入状态帧
            if (receivedFrame[0] != 0x01 && receivedFrame[1] != 0x02 && receivedFrame[1] != 0x04)
            {
                return;
            }

            // 检查帧长度是否足够
            if (receivedFrame.Length < 6)
            {
                Console.WriteLine("接收到的帧长度不足，无法解析！");
                return;
            }

            // 提取字节数字段（dataLength）
            byte dataLength = receivedFrame[2]; // 字节数字段位于第 3 位

            // 确保接收到的数据区长度合理
            if (bytesRead < 3 + dataLength)
            {
                Console.WriteLine("接收到的数据区长度不足，无法解析！");
                return;
            }

            // 提取数据区内容
            byte[] dataBytes = new byte[dataLength];
            Array.Copy(receivedFrame, 3, dataBytes, 0, dataLength); // 从第 4 位开始复制 dataLength 字节
           
            // 遍历每个字节，解析开关量状态
            //int channelNumber = 0; // 通道号从 0 开始
            lock (_lock)
            {
                string bitData = ConvertBytesToBit(dataBytes, dataLength-4);//只取32位
                                                                            // 确保 bitData 的长度为 32 位
                if (bitData.Length != 32)
                {
                    throw new ArgumentException("bitData 长度必须为 32 位");
                }

                // 分割 bitData 成两个 16 位的子字符串
                string BitData1 = bitData.Substring(0, 16); // 通道0~15
                string BitData2 = bitData.Substring(16, 16); // 通道16~31
                for (int i = BitData1.Length - 1; i >= 0; i--)
                {
                    // 检查当前位是 '0' 还是 '1'
                    char currentBit = BitData1[i];
                    bool isBitSet = (currentBit == '1');

                    // 根据 isBitSet 的值执行相应的操作
                    if (isBitSet)
                    {
                        // 当前位是 '1' 时的操作
                        Ctrlcenter.StatusBuffer[15 - i] = 1; // 有效状态为 1
                        Console.WriteLine($"通道 1 的第 {15 - i} 位开关量状态是 '1'");
                    }
                    else
                    {
                        // 当前位是 '0' 时的操作
                        Ctrlcenter.StatusBuffer[15 - i] = 0; // 无效状态为 0
                        Console.WriteLine($"通道 1 的第 {15 - i} 位开关量状态是 '0'");
                    }
                }
                for (int i = BitData2.Length - 1; i >= 0; i--)
                {
                    // 检查当前位是 '0' 还是 '1'
                    char currentBit = BitData2[i];
                    bool isBitSet = (currentBit == '1');

                    // 根据 isBitSet 的值执行相应的操作
                    if (isBitSet)
                    {
                        // 当前位是 '1' 时的操作
                        Ctrlcenter.StatusBuffer[31 - i] = 1; // 有效状态为 1
                        Console.WriteLine($"通道 1 的第 {31 - i} 位开关量状态是 '1'");
                    }
                    else
                    {
                        // 当前位是 '0' 时的操作
                        Ctrlcenter.StatusBuffer[31 - i] = 0; // 无效状态为 0
                        Console.WriteLine($"通道 1 的第 {31 - i} 位开关量状态是 '0'");
                    }
                }



                //foreach (byte b in dataBytes)
                //{
                //    // 每个字节有 8 位，分别对应 8 个通道
                //    for (int bitIndex = 0; bitIndex < 8; bitIndex++)
                //    {
                //        // 使用位移和按位与操作检查每一位
                //        bool isBitSet = (b & (1 << bitIndex)) != 0;

                //        if (isBitSet)
                //        {
                //            Motor_Manges.StatusBuffer[channelNumber ] = 1; // 有效状态为 1
                //            Console.WriteLine($"通道 {channelNumber} 的状态是有效的");
                //        }
                //        else
                //        {
                //            Motor_Manges.StatusBuffer[channelNumber] = 0; // 无效状态为 0
                //            Console.WriteLine($"通道 {channelNumber} 的状态是无效的");
                //        }

                //        channelNumber++;
                //    }
                //}
            }
        }

        public float ParseModbusInputStatus2(byte[] receivedFrame, int bytesRead)
        {
            float pressureValue=0;
            // 检查是否为Modbus输入状态帧
            if (receivedFrame[0] != 0x01 && receivedFrame[1] != 0x02 && receivedFrame[1] != 0x04)
            {
                return 0;
            }

            // 检查帧长度是否足够
            if (receivedFrame.Length < 6)
            {
                Console.WriteLine("接收到的帧长度不足，无法解析！");
                return 0;
            }

            // 提取字节数字段（dataLength）
            byte dataLength = receivedFrame[2]; // 字节数字段位于第 3 位

            // 确保接收到的数据区长度合理
            if (bytesRead < 3 + dataLength)
            {
                Console.WriteLine("接收到的数据区长度不足，无法解析！");
                return 0;
            }

            // 提取数据区内容
            byte[] dataBytes = new byte[dataLength];
            Array.Copy(receivedFrame, 3, dataBytes, 0, dataLength); // 从第 4 位开始复制 dataLength 字节

            // 遍历每个字节，解析开关量状态
            //int channelNumber = 0; // 通道号从 0 开始
            lock (_lock)
            {


                 pressureValue = ParsePressureData(dataBytes);
                Ctrlcenter.Get_Pressure = (int)pressureValue;
                //小数点左移2个单位
                 pressureValue = pressureValue / 100.0f; // 如果每个单位代表0.01个压力单位，需要除以100.0f
                Console.WriteLine($"解析得到的压力值为: {pressureValue} 单位KG");

            }
            return pressureValue;
        }

        public float ParseMotorPosition(byte[] receivedFrame, int bytesRead)
        {
            int positionValue = 0;

            if (bytesRead >= 7) // 确保至少读取了7个字节（包括帧头和位置值）
            {
                // 假设位置值从第4个到第7个字节开始，低位在前，高位在后
                // 转换为高位在前，低位在后的顺序
                byte[] reorderedBytes = new byte[4];
                reorderedBytes[0] = receivedFrame[5];
                reorderedBytes[1] = receivedFrame[6];
                reorderedBytes[2] = receivedFrame[3];
                reorderedBytes[3] = receivedFrame[4];

                // 解析为32位整数
                positionValue = (reorderedBytes[0] << 24) |
                                (reorderedBytes[1] << 16) |
                                (reorderedBytes[2] << 8) |
                                reorderedBytes[3];
            }
            Ctrlcenter.Motor_Get_SJ_Z_Position = positionValue;
            float position = ((float)positionValue)/1000.0f ;
            return -position ;
        }

        public float ParseTemp(byte[] receivedFrame, int bytesRead)
        {
            int tempValue = 0;

            if (bytesRead >= 7) // 确保至少读取了7个字节（包括帧头和位置值）
            {
                // 假设位置值从第4个到第7个字节开始，低位在前，高位在后
                // 转换为高位在前，低位在后的顺序
                byte[] reorderedBytes = new byte[2];
                reorderedBytes[0] = receivedFrame[3];
                reorderedBytes[1] = receivedFrame[4];


                // 解析为32位整数
                tempValue = (reorderedBytes[0] << 8) |
                                reorderedBytes[1];
            }
            Ctrlcenter.Motor_Get_SJ_Z_Position = tempValue;
            float position = ((float)tempValue) / 10.0f;
            return position;
        }
        public int ParsePressureData(byte[] byteData)
        {
            // 检查输入是否为4字节
            if (byteData.Length != 4)
            {
                throw new ArgumentException("输入的字节流必须是4字节");
            }

            // 将字节流转换为32位整数（Big-endian）
            int pressureValueDecimal = BitConverter.ToInt32(byteData, 0);

            // 如果系统字节序不是Big-endian，需要进行字节序转换
            if (BitConverter.IsLittleEndian)
            {
                pressureValueDecimal = SwapBytes(pressureValueDecimal);
            }

            // 假设每个单位代表1个压力单位
            int pressureValue = pressureValueDecimal;  // 如果每个单位代表1个压力单位，可以直接赋值
           
            return pressureValue;
        }

        private int SwapBytes(int value)
        {
            return (int)(((byte)(value & 0x000000FF) << 24) |
                           ((byte)((value & 0x0000FF00) >> 8) << 16) |
                           ((byte)((value & 0x00FF0000) >> 16) << 8) |
                           ((byte)((value & 0xFF000000) >> 24)));
        }

        private string ConvertBytesToBit(byte[] data , int bytesRead)
        {
            // 示例：将字节数据转换为BIT数据
            string bitData = "";

            for (int i = 0; i < bytesRead; i++)
            {
                bitData += Convert.ToString(data[i], 2).PadLeft(8, '0'); // 将每个字节转换为8位二进制字符串
            }
            return bitData;
        }

    }
}
