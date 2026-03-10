using System;

namespace Manual_paste.Tool
{
    internal class Modbus
    {
        //Modbus协议常量定义

        public  byte MODBUS_READ_COILS = 0x01; // 读线圈
        public  byte MODBUS_READ_DISCRETE_INPUTS = 0x02; // 读离散输入
        public  byte MODBUS_READ_HOLDING_REGISTERS = 0x03; // 读保持寄存器
        public  byte MODBUS_READ_INPUT_REGISTERS = 0x04; // 读输入寄存器
        public  byte MODBUS_WRITE_SINGLE_COIL = 0x05; // 写单个线圈
        public  byte MODBUS_WRITE_SINGLE_REGISTER = 0x06; // 写单个寄存器
        public  byte MODBUS_WRITE_MULTIPLE_COILS = 0x0F; // 写多个线圈
        public  byte MODBUS_WRITE_MULTIPLE_REGISTERS = 0x10; // 写多个寄存器

        // Modbus CRC校验封装函数
        // Modbus CRC校验封装函数，返回小端序字节数组
        private byte[] CalculateModbusCrc(byte[] data)
        {
            ushort crc = 0xFFFF; // 初始CRC值
            ushort polynomial = 0xA001; // Modbus CRC多项式

            foreach (byte b in data)
            {
                crc ^= b; // 异或当前字节

                for (int i = 0; i < 8; i++)
                {
                    if ((crc & 0x0001) != 0) // 检查最低位
                    {
                        crc >>= 1; // 右移一位
                        crc ^= polynomial; // 异或多项式
                    }
                    else
                    {
                        crc >>= 1; // 右移一位
                    }
                }
            }

            // 将ushort类型的CRC值转换为小端序字节数组
            byte lowByte = (byte)(crc & 0xFF); // 低字节
            byte highByte = (byte)(crc >> 8); // 高字节
            return new byte[] { lowByte, highByte };
        }

        public byte[] ModbusCode(byte station, byte functionCode, byte[] startAddress, byte[] quantity, byte[] data = null)
        {
            // 创建数据帧
            byte[] frame;
            if (functionCode == MODBUS_WRITE_MULTIPLE_COILS || functionCode == MODBUS_WRITE_MULTIPLE_REGISTERS) // 写入多个寄存器或线圈
            {
                frame = new byte[7 + 2 * quantity[1]];
                frame[0] = station; // 站号
                frame[1] = functionCode; // 功能码
                frame[2] = startAddress[0]; // 起始地址高位
                frame[3] = startAddress[1]; // 起始地址低位
                frame[4] = quantity[0]; // 寄存器数量高位
                frame[5] = quantity[1]; // 寄存器数量低位
                frame[6] = (byte)(2 * quantity[1]); // 字节数（每个寄存器2字节）
                for (int i = 0; i < quantity[1] * 2; i++) // 数据
                {
                    frame[7 + i] = data[i];
                }
            }
            else // 假设是读写单个寄存器，功能码0x03
            {
                frame = new byte[6];
                frame[0] = station; // 站号
                frame[1] = functionCode; // 功能码
                frame[2] = startAddress[0]; // 起始地址高位
                frame[3] = startAddress[1]; // 起始地址低位
                frame[4] = quantity[0]; // 寄存器数量高位
                frame[5] = quantity[1]; // 寄存器数量低位
            }

            // 计算CRC值
            byte[] crc = CalculateModbusCrc(frame);

            // 将CRC值附加到数据帧末尾
            byte[] modbusFrame = new byte[frame.Length + 2];
            frame.CopyTo(modbusFrame, 0);
            crc.CopyTo(modbusFrame, frame.Length);

            return modbusFrame;
        }
        public byte[] IntToByte(int num, byte[] addr)
        {

            addr[0] = (byte)(num >> 8); // 高位字节
            addr[1] = (byte)(num & 0xFF); // 低位字节

            return addr;
        }

        public byte[] Quitity_IntToByte(int num, byte[]addr)
        {
            int len = addr.Length;
            for (int i = 0; i < len; i++)
            {
                addr[i] = (byte)(num >> (8 * (len - 1 - i))); // 高位字节
            }

            return addr;
        }
        public  byte[] Position_IntToBytes(int value)
        {
            // 将整数转换为32位的补码形式
            int complement32 = value;

            // 取高16位和低16位
            int high16Bits = (complement32 >> 16) & 0xFFFF;
            int low16Bits = complement32 & 0xFFFF;

            //将高16位和低16位转换为字节数组
            //byte[] bytes = new byte[4];
            //bytes[0] = (byte)((high16Bits >> 8) & 0xFF); // 高16位的高8位
            //bytes[1] = (byte)(high16Bits & 0xFF);        // 高16位的低8位
            //bytes[2] = (byte)((low16Bits >> 8) & 0xFF);  // 低16位的高8位
            //bytes[3] = (byte)(low16Bits & 0xFF);         //低16位的低8位
            // 将高16位和低16位转换为字节数组，并将低16位与高16位对调
            byte[] bytes = new byte[4];
            bytes[0] = (byte)((low16Bits >> 8) & 0xFF);  // 低16位的高8位
            bytes[1] = (byte)(low16Bits & 0xFF);         // 低16位的低8位
            bytes[2] = (byte)((high16Bits >> 8) & 0xFF); // 高16位的高8位
            bytes[3] = (byte)(high16Bits & 0xFF);        // 高16位的低8位


            return bytes;
        }

        // 测试
        //public static void TestModbusCrc()
        //{
        //    // 示例数据1
        //    byte[] testData1 = { 0x01, 0x03, 0x00, 0x00, 0x00, 0x0A };
        //    byte[] crc1 = CalculateModbusCrc(testData1);
        //    Console.WriteLine("测试用例1 - 计算的CRC值: 0x" + BitConverter.ToString(crc1) );

        //    // 示例数据2
        //    byte[] testData2 = { 0x01, 0x10, 0x11, 0x0C, 0x00, 0x01, 0x02, 0x00, 0x0A };
        //    byte[] crc2 = CalculateModbusCrc(testData2);
        //    Console.WriteLine("测试用例2 - 计算的CRC值: 0x" + BitConverter.ToString(crc2) );
        //}
    }

}

