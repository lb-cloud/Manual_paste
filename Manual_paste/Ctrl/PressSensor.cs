using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Manual_paste.Tool;

namespace Manual_paste
{
    internal class PressSensor
    {
        private Tcp_Manages _tcp_Manages;

        public PressSensor(Tcp_Manages tcp_Manages)
        {
            _tcp_Manages = tcp_Manages;
            

        }
        public void  ReadPressValue()
        {
            TriggerEventToSendData(Definition.Ports[2].ID, Definition.Pressure_Read);
        }
        public void TriggerEventToSendData(int portnum, string msg)
        {

            // 触发 DataToSend 事件
            _tcp_Manages.RaiseDataToSendEvent(portnum, msg);
        }

    }
}
