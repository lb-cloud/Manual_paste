using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Manual_paste
{
    internal class Definition
    {
        public class PortInfo
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public int PortNumber { get; set; }
        }
        //modbus从站

        public class ModbusSlaveInfo
        {
            public byte ID { get; set; }
            public string Name { get; set; }
            public byte Station { get; set; }
            public int Baudrate { get; set; }
        }
        // 定义远程主机地址
        public const  string RemoteHost = "192.168.1.207";
        //public static  int[] Ports = { 8888, 9999 };
        public static PortInfo[] Ports = new PortInfo[8]
        {
            new PortInfo { ID = 0, Name = "IO输入模块", PortNumber = 1030 },
            new PortInfo { ID = 1, Name = "IO输出模块", PortNumber = 1031 },
            new PortInfo { ID = 2, Name = "压力传感器", PortNumber = 1032 },
            new PortInfo { ID = 3, Name = "加热条", PortNumber = 1033 },
            new PortInfo { ID = 4, Name = "刷胶电机Z", PortNumber = 1034},
            new PortInfo { ID = 5, Name = "保压电机Z", PortNumber = 1035},
            new PortInfo { ID = 6, Name = "保压电机Y" , PortNumber = 1036},
            new PortInfo { ID = 7,Name = "刷胶电机X" , PortNumber = 1037}
        };


        public static ModbusSlaveInfo[] MODBUS_SLAVES = new ModbusSlaveInfo[8]
        {
            new ModbusSlaveInfo { ID = 0 , Name ="IO_Input",Station =1,Baudrate=115200 },
            new ModbusSlaveInfo { ID = 1 , Name ="IO_Output",Station =1,Baudrate=115200 },
            new ModbusSlaveInfo { ID = 2 , Name ="Pressure_Sensor",Station =1,Baudrate=115200 },
            new ModbusSlaveInfo { ID = 3 , Name ="Heat_Bar",Station =1,Baudrate=115200 },
            new ModbusSlaveInfo { ID = 4 , Name ="Z_Brush_Motor",Station =1,Baudrate=115200 },
            new ModbusSlaveInfo { ID = 5 , Name ="Z_Pressure_Motor",Station =1,Baudrate=115200 },
            new ModbusSlaveInfo { ID = 6 , Name ="Y_Pressure_Motor",Station =1,Baudrate=115200 },
            new ModbusSlaveInfo { ID = 7 , Name ="X_Brush_Motor",Station =1,Baudrate=115200 }

        };


        // 静态字段,IO模块指令
        /// <summary>
        /// /input
        /// </summary>
        public const string IO_Input_Read_Status = "01 02 00 00 00 20 79 D2 ";// 读取32个IO输入状态
        public const string IO_Input_Read_Status2 = "01 04 00 80 00 02 70 23 ";//读取32个IO输入状态（读寄存器）
        public const string IO_Input_Read_Status3 = "01 04 00 80 00 04 F0 21 ";
        public const string IO_Input_AutoUp_Mode = "01 06 00 3F 00 01 78 06 ";// 自动上传IO输入状态模式
                                                                              //public const string  Change_Station = "01 06 00 43 00 02 F9 DF ";// 修改站号

        //传感器序号
        public const int SENSOR_0 = 0; //急停       //默认1
        public const int SENSOR_1 = 1; //刷胶x轴左极限 //默认1
        public const int SENSOR_2 = 2; //刷胶x轴原点 //默认0
        public const int SENSOR_3 = 3; //刷胶x轴右边极限 //默认1
        public const int SENSOR_4 = 4; //刷胶z轴下极限 //默认0
        public const int SENSOR_5 = 5; //刷胶z轴原点  //默认0
        public const int SENSOR_6 = 6; //刷胶z轴上极限//默认0
        public const int SENSOR_7 = 7; //刷胶气缸原点  //默认0
        public const int SENSOR_8 = 8; //刮胶气缸原点 //默认0
        public const int SENSOR_9 = 9;   //保压z轴下极限 //默认1
        public const int SENSOR_10 = 10; //保压z轴原点   //默认0
        public const int SENSOR_11 = 11; //保压z轴上极限  //默认1
        public const int SENSOR_12 = 12; //保压Y轴远极限  //默认1
        public const int SENSOR_13 = 13; //保压Y轴原点   //默认0
        public const int SENSOR_14 = 14; //保压Y轴近极限  //默认1
        public const int SENSOR_15 = 15; //刷胶操作按钮   //默认0
        public const int SENSOR_16 = 16; //物料升降气缸原点 //默认0
        public const int SENSOR_17 = 17; //保压操作按钮  //默认0

        //输出点位
        public const int OUTPUT_0 = 0; //IO输出0
        public const int OUTPUT_1 = 1; //IO输出1
        public const int OUTPUT_2 = 2; //IO输出2
        public const int OUTPUT_3 = 3; //刷胶
        public const int OUTPUT_4 = 4; //刮胶
        public const int OUTPUT_5 = 5; //加热
        public const int OUTPUT_6 = 6; //刷胶物料升降
        public const int OUTPUT_7 = 7; //IO输出7

        // 静态字段,电机指令
        //伺服
        //刷胶z轴
        public const string Motor4_forward  = "01 10 31 00 00 01 02 00 03 C6 92 ";
        public const string Motor4_backward = "01 10 31 00 00 01 02 00 05 46 90 ";
        public const string Motor4_stop_e   = "01 10 31 00 00 01 02 00 21 46 8B  "; //报error
        public const string Motor4_unstop_e = "01 10 31 00 00 01 02 00 01 47 53";
        public const string Motor4_stop     = "01 10 0D 05 00 01 02 00 01 BB 05  "; //不报error
        public const string Motor4_zero     = "01 10 05 1E 00 01 02 00 06 70 EC  ";
        public const string Motor4_enable   = "01 10 31 00 00 01 02 00 01 47 53 ";
        public const string Motor4_disable  = "01 10 31 00 00 01 02 00 00 86 93 ";
        public const string Motor4_mode_speed    = "01 10 02 00 00 01 02 00 00 85 90  ";
        public const string Motor4_mode_position = "01 10 02 00 00 01 02 00 01 44 50  ";
        public const string Motor4_abs_position = "01 10 31 00 00 01 02 00 09 46 95";
        public const string Motor4_get_position = "01 03 0B 07 00 02 77 EE";
        public const string Motor4_SetSpeed  = "01 10 06 04 00 01 02 00 20 C0 0C ";

        //保压z轴
        public const string Motor5_forward  = "01 10 31 00 00 01 02 00 03 C6 92 ";
        public const string Motor5_backward = "01 10 31 00 00 01 02 00 05 46 90";
        public const string Motor5_stop_e   = "01 10 31 00 00 01 02 00 21 46 8B  "; //报error
        public const string Motor5_unstop_e = "01 10 31 00 00 01 02 00 01 47 53";
        public const string Motor5_stop     = "01 10 0D 05 00 01 02 00 01 BB 05  "; //不报error
        public const string Motor5_zero     = "01 10 05 1E 00 01 02 00 06 70 EC  ";
        public const string Motor5_enable   = "01 10 31 00 00 01 02 00 01 47 53 ";
        public const string Motor5_disable  = "01 10 31 00 00 01 02 00 00 86 93 ";
        public const string Motor5_mode_speed    = "01 10 02 00 00 01 02 00 00 85 90  ";
        public const string Motor5_mode_position = "01 10 02 00 00 01 02 00 01 44 50  ";
        public const string Motor5_abs_position = "01 10 31 00 00 01 02 00 09 46 95";
        public const string Motor5_get_position = "01 03 0B 07 00 02 77 EE";
        public const string Motor5_SetSpeed  = "01 10 06 04 00 01 02 00 20 C0 0C ";

        //保压Y轴
        public const string Motor6_forward  = "01 10 31 00 00 01 02 00 03 C6 92 ";
        public const string Motor6_backward = "01 10 31 00 00 01 02 00 05 46 90";
        public const string Motor6_stop_e   = "01 10 31 00 00 01 02 00 21 46 8B  "; //报error
        public const string Motor6_unstop_e = "01 10 31 00 00 01 02 00 01 47 53";
        public const string Motor6_stop     = "01 10 0D 05 00 01 02 00 01 BB 05  "; //不报error
        public const string Motor6_stop_rest = "01 10 0D 05 00 01 02 00 00 7A C5";//不报error急停的复位
        public const string Motor6_setposition_zero    = "01 10 05 1E 00 01 02 00 06 70 EC  ";
        public const string Motor6_enable   = "01 10 31 00 00 01 02 00 01 47 53 ";
        public const string Motor6_disable  = "01 10 31 00 00 01 02 00 00 86 93 ";
        public const string Motor6_mode_speed    = "01 10 02 00 00 01 02 00 00 85 90  ";
        public const string Motor6_mode_position = "01 10 02 00 00 01 02 00 01 44 50 ";
        public const string Motor6_abs_position = "01 10 31 00 00 01 02 00 09 46 95";
        public const string Motor6_get_position = "01 03 0B 07 00 02 77 EE";
        public const string Motor6_SetSpeed  = "01 10 06 04 00 01 02 00 20 C0 0C ";

        //步进
        //刷胶X轴
        public const string Motor7_run              = "01 06 60 02 00 10 37 C6  ";
        public const string Motor7_forward          = "01 06 00 07 00 01 F9 CB  ";
        public const string Motor7_backward         = "01 06 00 07 00 00 38 0B ";
        public const string Motor7_stop             = "01 06 60 02 00 40 37 FA ";
        public const string Motor7_zero             = "04 06 65 00 00 01 57 B2 ";
        public const string Motor7_enable           = "01 06 00 0F 00 01 78 09 ";
        public const string Motor7_disable          = "01 06 00 0F 00 00 B9 C9 ";
        public const string Motor7_mode_speed       = "01 06 62 00 00 02 17 B3 ";
        public const string Motor7_mode_position    = "01 06 62 00 00 01 57 B2  ";
        public const string Motor7_get_position     = "01 03 0B 07 00 02 77 EE";
        public const string Motor7_SetSpeed         = "01 06 62 03 00 0A E6 75 ";


        //读压力
        public const string Pressure_Read = "01 03 06 06 00 02 24 82 ";
        //压力置零
        public const string Pressure_Zero = "01 10 06 2A 00 02 04 00 00 00 01 9B A8";

        //读温度
        public const string Temp_Read = "01 03 00 01 00 01 D5 CA  ";



        // 或者使用静态属性
        public static string GlobalDefineProperty { get; set; } = "SomeGlobalValue";
    }
}
