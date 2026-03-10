using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Manual_paste.Tool;

namespace Manual_paste
{
    internal class TempSensor
    {
        private Tcp_Manages _tcp_Manages;

        public TempSensor(Tcp_Manages tcp_Manages)
        {
            _tcp_Manages = tcp_Manages;
            

        }
        public void  ReadTempValue()
        {
            TriggerEventToSendData(Definition.Ports[3].ID, Definition.Temp_Read);
        }
        public void TriggerEventToSendData(int portnum, string msg)
        {

            // 触发 DataToSend 事件
            _tcp_Manages.RaiseDataToSendEvent(portnum, msg);
        }

    }
}
