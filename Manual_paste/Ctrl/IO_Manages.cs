// SomeOtherClass.cs
using System;
using System.Runtime.CompilerServices;
using Manual_paste.Tool;

namespace Manual_paste
{
    internal class IOmanages
    {
        private Tcp_Manages _tcp_Manages;
        private Modbus io_Modbus;
        private int IO_OUTPUT_NUMBER = 16; //IO输出口数量
        private int IO_INPUT_NUMBER = 32; //IO输入口数量

        public byte IO_OUTPUT_CMD_OPEN_HIGH  = 0xFF; //打开命令高位
        public byte IO_OUTPUT_CMD_OPEN_LOW   = 0x00; //打开命令低位

        public byte IO_OUTPUT_CMD_CLOSE_HIGH = 0x00; //关闭命令高位
        public byte IO_OUTPUT_CMD_CLOSE_LOW  = 0x00; //关闭命令低位



        


        public IOmanages(Tcp_Manages tcp_Manages)
        {
            _tcp_Manages = tcp_Manages;
            io_Modbus = new Modbus();
           
        }
        /// <summary>
        /// 打开输出端口
        /// </summary>
        /// <param name="ionum"></param>
        public void IO_OutPut_Open(int ionum)
        {
            //检查IO口是否在范围1~16
            if (ionum < 0 || ionum > IO_OUTPUT_NUMBER)
            {
                Console.WriteLine("IO口不在范围1~16");
                return;
            }
            //ionum = ionum - 1; // 数组索引从0开始
            byte[] addr = io_Modbus.IntToByte(ionum, new byte[2]);
            byte[] data = { IO_OUTPUT_CMD_OPEN_HIGH, IO_OUTPUT_CMD_OPEN_LOW };
            byte[] mes = io_Modbus.ModbusCode(Definition.MODBUS_SLAVES[0].Station,io_Modbus.MODBUS_WRITE_SINGLE_COIL,addr , data);
            string res = BitConverter.ToString(mes, 0).Replace("-", "");

            //发送数据到IO模块
            TriggerEventToSendData(Definition.Ports[1].ID, res);
        
        }

        /// <summary>
        /// 关闭输出端口
        /// </summary>
        /// <param name="num"></param>
        public void IO_OutPut_Close(int ionum)
        {
            //检查IO口是否在范围0~15
            if (ionum < 0 || ionum > IO_OUTPUT_NUMBER)
            {
                Console.WriteLine("IO口不在范围0~15");
                return;
            }
            //ionum = ionum - 1; // 数组索引从0开始
            byte[] addr = io_Modbus.IntToByte(ionum, new byte[2]);
            byte[] data = { IO_OUTPUT_CMD_CLOSE_HIGH, IO_OUTPUT_CMD_CLOSE_LOW };
            byte[] mes = io_Modbus.ModbusCode(Definition.MODBUS_SLAVES[0].Station, io_Modbus.MODBUS_WRITE_SINGLE_COIL, addr, data);
            string res = BitConverter.ToString(mes, 0).Replace("-", " ");

            //发送数据到IO模块
            TriggerEventToSendData(Definition.Ports[1].ID, res);

        }
        public void IO_Input_Read(int ionum)
        {
            //检查IO口是否在范围1~32
            if (ionum < 1 || ionum > IO_INPUT_NUMBER)
            {
                Console.WriteLine("IO口不在范围1~32");
                return;
            }
            
        }
        public void IO_Input_Read_All()
        {
            TriggerEventToSendData(Definition.Ports[0].ID, Definition.IO_Input_Read_Status3);
        }

        
        public void TriggerEventToSendData(int portnum, string msg)
        {

            // 触发 DataToSend 事件
            _tcp_Manages.RaiseDataToSendEvent(portnum, msg);
        }
    }
}
