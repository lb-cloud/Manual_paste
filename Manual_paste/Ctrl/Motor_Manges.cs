using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Manual_paste.Tool;

namespace Manual_paste
{
    internal class Motor_Manges
    {
        
        private Tcp_Manages _tcp_Manages;
        private Modbus _modot_Modbus;


        public static bool Sensor0_Flag = false;
        public static bool Sensor1_Flag = false;
        public static bool Sensor2_Flag = false;
        public static bool Sensor3_Flag = false;
        public static bool Sensor4_Flag = false;
        public static bool Sensor5_Flag = false;
        public static bool Sensor6_Flag = false;
        public static bool Sensor7_Flag = false;
        public static bool Sensor8_Flag = false;
        public static bool Sensor9_Flag = false;
        public static bool Sensor10_Flag = false;
        public static bool Sensor11_Flag = false;
        public static bool Sensor12_Flag = false;
        public static bool Sensor13_Flag = false;
        public static bool Sensor14_Flag = false;
        public static bool Sensor15_Flag = false;
        public static bool Sensor16_Flag = false;

        public bool SJ_LEFT_Flag = false;
        public bool SJ_RIGHT_Flag = false;
        public bool SJ_UP_Flag = false;
        public bool SJ_DOWN_Flag = false;

        public bool BY_FORWARD_Flag = false;
        public bool BY_BACKWARD_Flag = false;
        public bool BY_UP_Flag = false;
        public bool BY_DOWN_Flag = false;
        //步进
        public byte SET_STEP_SPEED_ADDR_HIGH = 0x62;
        public byte SET_STEP_SPEED_ADDR_LOW  = 0x03;

        //伺服

        //速度地址
        public byte SET_SPEED_ADDR_HIGH = 0x06;
        public byte SET_SPEED_ADDR_LOW = 0x04;
        public byte SET_SPEED_QUITYS = 0x01;

        //位置地址
        public byte SET_POSITION_ADDR_HIGH = 0x11;
        public byte SET_POSITION_ADDR_LOW = 0x0C;
        public byte SET_POSITION_QUITYS = 0x02;
        //绝对位置速度
        public byte SET_ABS_POSITION_SPEED_ADDR_HIGH = 0x11;
        public byte SET_ABS_POSITION_SPEED_ADDR_LOW = 0x0E;
        public byte SET_ABS_POSITION_SPEED_QUITYS = 0x01;




        public Motor_Manges(Tcp_Manages tcp_Manages) 
        {
            _tcp_Manages = tcp_Manages;
            _modot_Modbus = new Modbus();


        }

        public void Motor_Enable(int id)
        {
            switch (id)
            {
                case 4:
                    TriggerEventToSendData(id,Definition.Motor4_enable );
                    break;
                case 5:
                    TriggerEventToSendData(id, Definition.Motor5_enable);
                    break;
                case 6:
                    TriggerEventToSendData(id, Definition.Motor6_enable);
                    break;
                case 7:
                    TriggerEventToSendData(id, Definition.Motor7_enable);
                    break;
                default:
                    break;
            }
            

        }
        public void Motor_Disable( int id )
        {
            switch (id)
            {
                case 4:
                    TriggerEventToSendData(id, Definition.Motor4_disable);
                    break;
                case 5:
                    TriggerEventToSendData(id, Definition.Motor5_disable);
                    break;
                case 6:
                    TriggerEventToSendData(id, Definition.Motor6_disable);
                    break;
                case 7:
                    TriggerEventToSendData(id, Definition.Motor7_disable);
                    break;
                    default:
                        break;
            }

        }

        public void Motor_Set_Mode(int id, string mode)
        {
            
            switch (id)
            {
                case 4:
                    TriggerEventToSendData(id, mode);
                    break;
                case 5:
                    TriggerEventToSendData(id, mode);
                    break;
                case 6:
                    TriggerEventToSendData(id, mode);
                    break;
                case 7:
                    TriggerEventToSendData(id, mode);
                    break;
                default:
                    break;
                        
            }

        }
       
        public void Motor_Set_Speed(int id ,int speed)
        {

            switch (id)
            {
                case 4:
                    TriggerEventToSendData(id, Get_speed_code(id,speed));

                    break;
                case 5:
                    TriggerEventToSendData (id, Get_speed_code(id, speed));
                    break;
                case 6:
                    TriggerEventToSendData(id, Get_speed_code(id, speed));
                    break;
                case 7:

                    TriggerEventToSendData(id, Get_speed_code(id, speed));
                    break;

            }
        }
        public void Motor_Run_Position(int id, int position)
        {
            switch (id)
            {
                case 4:
                    Motor_Abs_ToPosition(id);
                    TriggerEventToSendData(id, Get_position_code(id, position));
                    break;
                case 5:
                    Motor_Abs_ToPosition(id);
                    TriggerEventToSendData(id, Get_position_code(id, position));
                    break;
                case 6:
                    Motor_Abs_ToPosition(id);
                    TriggerEventToSendData(id, Get_position_code(id, position));
                    break;
                case 7:
                    TriggerEventToSendData(id, Get_position_code(id, position));
                    break;

            }
        }
        public void Motor_Get_Position(int id)
        {
            switch (id)
            {
                case 4:
                        TriggerEventToSendData(id, Definition.Motor4_get_position);
                        break;
                    case 5:
                        TriggerEventToSendData(id, Definition.Motor5_get_position);
                        break;
                    case 6:
                        TriggerEventToSendData(id, Definition.Motor6_get_position);
                        break;
                    case 7:
                        TriggerEventToSendData(id, Definition.Motor7_get_position);
                        break;
            }
        }
        public void Motor_Forward(int id )
        {
            switch (id) {
                case 4:
                    Motor_UnStop(id);
                    TriggerEventToSendData(id, Definition.Motor4_forward);
                    break;
                case 5:
                    Motor_UnStop(id);
                    TriggerEventToSendData(id, Definition.Motor5_forward);
                    break;
                case 6:
                    Motor_UnStop(id);
                    TriggerEventToSendData(id, Definition.Motor6_forward);
                    break;
                case 7:
                    TriggerEventToSendData(id, Definition.Motor7_forward);
                   
                   
                    TriggerEventToSendData(id, Definition.Motor7_run);
                    break;
                    default:
                    break;
            }

        }

        public void Motor_Backward(int id )
        {
            switch (id)
                { case 4:
                    Motor_UnStop(id);
                    TriggerEventToSendData(id, Definition.Motor4_backward);
                    break;
                  case 5:
                    Motor_UnStop(id);
                    TriggerEventToSendData(id, Definition.Motor5_backward);
                    break;
                  case 6:
                    Motor_UnStop(id);
                    TriggerEventToSendData(id, Definition.Motor6_backward);
                    break;
                  case 7:
                        
                    TriggerEventToSendData(id, Definition.Motor7_backward);
                   
                    TriggerEventToSendData(id, Definition.Motor7_run);
                    break;
                    default:
                        break;
                }
                        

        }
        public void Motor_Abs_ToPosition(int id )
        {
            switch(id)
            {
                case 4:
                    TriggerEventToSendData(id, Definition.Motor4_abs_position);
                    
                    break;
                case 5:
                    TriggerEventToSendData(id, Definition.Motor5_abs_position);
                    break;
                case 6:
                    TriggerEventToSendData(id, Definition.Motor6_abs_position);
                    break;
                case 7:
                    //TriggerEventToSendData(id, Definition.Motor7_abs_position);
                    break;
            }

        }
        public void Motor_Abs_ToPosition_Set_Speed(int id ,int speed)
        {
            switch (id)
            {
                case 4:
                    TriggerEventToSendData(id, Get_abs_position_speed_code(id, speed));
                    break;
                case 5:
                    TriggerEventToSendData(id, Get_abs_position_speed_code(id, speed));
                    break;
                case 6:
                    TriggerEventToSendData(id, Get_abs_position_speed_code(id, speed));
                    break;
                case 7:
                    TriggerEventToSendData(id, Get_abs_position_speed_code(id, speed));
                    break;


            }

        }

        public void Motor_Stop(int id)
        {
            switch (id) 
            {
                case 4:
                    TriggerEventToSendData(id, Definition.Motor4_stop_e);
                    break;
                case 5:
                    TriggerEventToSendData(id, Definition.Motor5_stop_e);
                    break;
                case 6:
                    TriggerEventToSendData(id, Definition.Motor6_stop_e);
                    break;
                case 7:
                    TriggerEventToSendData(id, Definition.Motor7_stop);
                    break;

                    default:
                    break;
            }

        }
        public void Motor_UnStop(int id)
        {
            switch (id)
            {
                case 4:
                    TriggerEventToSendData(id, Definition.Motor4_unstop_e);
                    break;
                case 5:
                    TriggerEventToSendData(id, Definition.Motor5_unstop_e);
                    break;
                case 6:
                    TriggerEventToSendData(id, Definition.Motor6_unstop_e);
                    break;
                case 7:
                    
                    break;

                default:
                    break;
            }

        }


        public string Get_speed_code(int id, int speed)
        {
            byte[] addr;
            byte[] quitys;
            byte[] speeds;
            byte[] mes;

            if (id == 7)
            {
                speeds = _modot_Modbus.IntToByte(speed, new byte[2]);
                //quitys = _modot_Modbus.IntToByte(1, new byte[2]);
                addr = new byte[] { SET_STEP_SPEED_ADDR_HIGH, SET_STEP_SPEED_ADDR_LOW };
                mes = _modot_Modbus.ModbusCode(Definition.MODBUS_SLAVES[id].Station, _modot_Modbus.MODBUS_WRITE_SINGLE_REGISTER, addr, speeds);
                string res = BitConverter.ToString(mes, 0).Replace("-", "");

                return res;
            }
            else
            {
                speeds = _modot_Modbus.IntToByte(speed, new byte[2]);
                quitys = _modot_Modbus.IntToByte(SET_SPEED_QUITYS, new byte[2]);
                addr = new byte[] { SET_SPEED_ADDR_HIGH, SET_SPEED_ADDR_LOW };
                mes = _modot_Modbus.ModbusCode(Definition.MODBUS_SLAVES[id].Station, _modot_Modbus.MODBUS_WRITE_MULTIPLE_REGISTERS, addr, quitys, speeds);
                string res = BitConverter.ToString(mes, 0).Replace("-", "");

                return res;
            }


        }
        public string Get_position_code(int id, int position)
        {
            byte[] addr;
            byte[] quitys;
            byte[] positions;
            byte[] mes;
            positions = _modot_Modbus.Position_IntToBytes(position);
            quitys = _modot_Modbus.Quitity_IntToByte(SET_POSITION_QUITYS, new byte[2]);
            addr = new byte[] { SET_POSITION_ADDR_HIGH, SET_POSITION_ADDR_LOW };
            mes = _modot_Modbus.ModbusCode(Definition.MODBUS_SLAVES[id].Station, _modot_Modbus.MODBUS_WRITE_MULTIPLE_REGISTERS, addr, quitys, positions);
            string res = BitConverter.ToString(mes, 0).Replace("-", "");

            return res;
        }
        public string Get_abs_position_speed_code(int id, int speed)
        {
            byte[] addr;
            byte[] quitys;
            byte[] speeds;
            byte[] mes;
            speeds = _modot_Modbus.IntToByte(speed, new byte[2]);
            quitys = _modot_Modbus.Quitity_IntToByte(SET_ABS_POSITION_SPEED_QUITYS, new byte[2]);
            addr = new byte[] { SET_ABS_POSITION_SPEED_ADDR_HIGH, SET_ABS_POSITION_SPEED_ADDR_LOW };
            mes = _modot_Modbus.ModbusCode(Definition.MODBUS_SLAVES[id].Station, _modot_Modbus.MODBUS_WRITE_MULTIPLE_REGISTERS, addr, quitys, speeds);
            string res = BitConverter.ToString(mes, 0).Replace("-", "");

            return res;

        }



        public void TriggerEventToSendData(int portnum, string msg)
        {
            
            // 触发 DataToSend 事件
            _tcp_Manages.RaiseDataToSendEvent(portnum, msg);
        }

    }
}
