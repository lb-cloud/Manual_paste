using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Manual_paste;
using Manual_paste.Tool;

namespace Manual_paste
{
    public partial class Form1 : Form
    {
        private float X;//当前窗体的宽度
        private float Y;//当前窗体的高度
                        // 定义8个端口号
        bool CtrlSJ_Falg = false;
        bool CtrlBY_Flag = false;
        bool CtrlJR_Flag = false;
        private Ctrlcenter ctrlcenter; 
       
        public Form1()
        {
            InitializeComponent();
            AutoControlSize.RegisterFormControl(this);

            ctrlcenter = new Ctrlcenter(UpdateUI);
            ctrlcenter.Main_init();




        }


        private void Form1_Resize(object sender, EventArgs e)
        {
            AutoControlSize.ChangeFormControlSize(this);
        }

        private void Tcp1_Send_Click(object sender, EventArgs e)
        {
            string data = "ff";
            //tcp_Manages.Tcp_Client_Send(Definition.Ports[0].ID, Definition.Motor1_forward);
            //ctrlcenter.io_Manages .TriggerEventToSendData(0, Definition.IO_Input_AutoUp_Mode);
            //ctrlcenter.io_Manages.IO_OutPut_Close(5);
        }
        private void Tcp2_Send_Click(object sender, EventArgs e)
        {

            //ctrlcenter.io_Manages.IO_OutPut_Open(5);
        
        }

        // 更新 UI 的方法
        private void UpdateUI(int port, string response)
        {
            // 确保在 UI 线程上更新控件
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<int, string>(UpdateUI), port, response);
            }
            else
            {
                switch (port)
                {
                    case 0:
                   
                        break;
                    case 1:
                   
                        break;
                    case 2:
                       
                        textBox15.Text = response; //压力
                        break;
                    case 3:
                        
                        textBox5.Text = response;//温度
                        break;
                    case 4:
                       
                        textBox6.Text = response; //刷胶Z位置
                        break;
                    case 5:
                       
                        break;
                    case 6:
                       
                        break;
                    case 7:
                        
                        break;
                    case 1030:
                        textBoxMain.AppendText($"从端口 {port} 收到: {response}{Environment.NewLine}");
                        // 将滚动条滚动到底部
                        textBoxMain.ScrollToCaret();
                        break;
                    case 1031:
                        textBoxMain.AppendText($"从端口 {port} 收到: {response}{Environment.NewLine}");
                        // 将滚动条滚动到底部
                        textBoxMain.ScrollToCaret();
                        break;
                    case 1032:
                        textBoxMain.AppendText($"从端口 {port} 收到: {response}{Environment.NewLine}");
                        // 将滚动条滚动到底部
                        textBoxMain.ScrollToCaret();
                        break;
                    case 1033:
                        textBoxMain.AppendText($"从端口 {port} 收到: {response}{Environment.NewLine}");
                        // 将滚动条滚动到底部
                        textBoxMain.ScrollToCaret();
                        break;
                    case 1034:
                        textBoxMain.AppendText($"从端口 {port} 收到: {response}{Environment.NewLine}");
                        // 将滚动条滚动到底部
                        textBoxMain.ScrollToCaret();
                        break;
                    case 1035:
                        textBoxMain.AppendText($"从端口 {port} 收到: {response}{Environment.NewLine}");
                        // 将滚动条滚动到底部
                        textBoxMain.ScrollToCaret();
                        break;
                    case 1036:
                        textBoxMain.AppendText($"从端口 {port} 收到: {response}{Environment.NewLine}");
                        // 将滚动条滚动到底部
                        textBoxMain.ScrollToCaret();
                        break;
                    case 1037:
                        textBoxMain.AppendText($"从端口 {port} 收到: {response}{Environment.NewLine}");
                        // 将滚动条滚动到底部
                        textBoxMain.ScrollToCaret();
                        break;


                }
            }
        }
        //所有button触发事件
        private void btn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            //MessageBox.Show(btn.Name.ToString());//显示按钮name属性对应的字符串
           switch (btn.Tag.ToString())
            {
                // case "Tcp1_Send": MessageBox.Show(btn.Name.ToString()); break;
                //case "Tcp2_Send": MessageBox.Show(btn.Name.ToString()); break;
                case "CTRLSJ": //刷胶
                    ctrlcenter._running1 = true;
                    break;
                case "CTRLBY": //保压
                    ctrlcenter._running2 = true;
                    break;
                case "CTRLJR": //加热控制
                    if(CtrlJR_Flag ==false)
                    {
                        ctrlcenter.io_Manages.IO_OutPut_Open(Definition.OUTPUT_5);
                        btn.Text = "加热中";
                        btn.BackColor = Color.Yellow;
                        CtrlJR_Flag =true;
                    }
                    else if(CtrlJR_Flag ==true)
                    {
                        ctrlcenter.io_Manages.IO_OutPut_Close(Definition.OUTPUT_5);
                        btn.Text = "加热";
                        btn.BackColor = Color.Transparent;
                        CtrlJR_Flag = false;

                    }
                        break;
                case "SYSINIT": //系统初始
                    textBoxMain.Text = null;
                    ctrlcenter.TCP_Reconnect(); //tcp端口重连
                    ctrlcenter.Motor_Program_init_();//电机回零位
                    break;
                case "MSJXF": //刷胶电机x正转
                    ctrlcenter.motor_Manges.Motor_Forward(ctrlcenter.Motor_SJ_X);
                    break;
                case "MSJXB": //刷胶电机x反转
                    ctrlcenter.motor_Manges.Motor_Backward(ctrlcenter.Motor_SJ_X);
                    break;
                case "MSJXS": //刷胶电机x停止
                    ctrlcenter.motor_Manges.Motor_Stop(ctrlcenter.Motor_SJ_X);
                    break;
                case "MSJZF": //刷胶电机y正转
                    ctrlcenter.motor_Manges.Motor_Forward(ctrlcenter.Motor_SJ_Z);
                    break;
                case "MSJZB": //刷胶电机y反转
                    ctrlcenter.motor_Manges.Motor_Backward(ctrlcenter.Motor_SJ_Z);
                    break;
                case "MSJZS": //刷胶电机y停止
                    ctrlcenter.motor_Manges.Motor_Stop(ctrlcenter.Motor_SJ_Z);
                    break;
                case "MBYYF": //保压电机y轴正转
                    ctrlcenter.motor_Manges.Motor_Forward(ctrlcenter.Motor_BY_Y);
                    break;
                case "MBYYB": //保压电机y轴反转
                    ctrlcenter.motor_Manges.Motor_Backward(ctrlcenter.Motor_BY_Y);
                    break;
                case "MBYYS": //保压电机y轴停止
                    ctrlcenter.motor_Manges.Motor_Stop(ctrlcenter.Motor_BY_Y);
                    break;
                case "MBYZF": //保压电机z轴正转
                    ctrlcenter.motor_Manges.Motor_Forward(ctrlcenter.Motor_BY_Z);
                    break;
                case "MBYZB": //保压电机z轴反转
                    ctrlcenter.motor_Manges.Motor_Backward(ctrlcenter.Motor_BY_Z);
                    break;
                case "MBYZS": //保压电机z轴停止
                    ctrlcenter.motor_Manges.Motor_Stop(ctrlcenter.Motor_BY_Z);
                    break;
                case "ASJOUT": //刷胶气缸伸出
                    ctrlcenter.io_Manages.IO_OutPut_Open(Definition.OUTPUT_3);
                    break;
                case "ASJIN": //刷胶气缸收回
                    ctrlcenter.io_Manages.IO_OutPut_Close(Definition.OUTPUT_3);
                    break;
                case "AGJOUT": //刮胶气缸伸出
                    ctrlcenter.io_Manages.IO_OutPut_Open(Definition.OUTPUT_4);
                    break;
                case "AGJIN": //刮胶气缸收回
                    ctrlcenter.io_Manages.IO_OutPut_Close(Definition.OUTPUT_4);
                    break;
                case "HOTSTART": //加热启动
                    ctrlcenter.io_Manages.IO_OutPut_Open(Definition.OUTPUT_5);
                    break;
                case "HOTSTOP": //加热停止
                    ctrlcenter.io_Manages.IO_OutPut_Close(Definition.OUTPUT_5);
                    break;
                case "AUPDOWNOUT": //升降气缸
                    ctrlcenter.io_Manages.IO_OutPut_Open(Definition.OUTPUT_6);
                    break;
                case "AUPDOWNIN": //升降气缸
                    ctrlcenter.io_Manages.IO_OutPut_Close(Definition.OUTPUT_6);
                    break;
                case "red":
                    ctrlcenter.io_Manages.IO_OutPut_Open(Definition.OUTPUT_0);
                    break;
                case "green":
                    ctrlcenter.io_Manages.IO_OutPut_Open(Definition.OUTPUT_1);
                    break;
                case "yellow": 
                    ctrlcenter.io_Manages.IO_OutPut_Open(Definition.OUTPUT_2);
                    break;
                    //...
            }
        }

        //texbox软键盘触发事件
        private void tb_Click(object sender, EventArgs e)
        {
            TextBox tb_temp = (TextBox)sender;
            FrmSoftKey.input = tb_temp.Text;
            // 获取 TextBox 的屏幕位置
            Point textboxLocation = tb_temp.PointToScreen(Point.Empty);
            // 创建一个新的窗体
            FrmSoftKey frmSoftKey = new FrmSoftKey();
            // 计算窗体的位置
            int popupX = textboxLocation.X;
            int popupY = textboxLocation.Y;
            // 设置窗体的位置
            frmSoftKey.Location = new Point(popupX, popupY);
            // 显示窗体
            frmSoftKey.ShowDialog();
            //MessageBox.Show("显示键盘之后");
            //MessageBox.Show(FrmSoftKey.input);
            if (FrmSoftKey.confirm && FrmSoftKey.input!= null)
            {
                tb_temp.Text = FrmSoftKey.input;
                tb_temp.SelectionStart = tb_temp.Text.Length;
                tb_temp.SelectionLength = 0;

                switch (tb_temp.Tag.ToString())
                {
                    case "SJX":
                        ctrlcenter.motor_Manges.Motor_Set_Speed(ctrlcenter.Motor_SJ_X, int.Parse(FrmSoftKey.input));
                        break;
                    case "SJZ":
                        ctrlcenter.motor_Manges.Motor_Abs_ToPosition_Set_Speed(ctrlcenter.Motor_SJ_Z, int.Parse(FrmSoftKey.input));
                        break;
                    case "BYY":
                        ctrlcenter.motor_Manges.Motor_Set_Speed(ctrlcenter.Motor_BY_Y, int.Parse(FrmSoftKey.input));
                        break;
                    case "BYZ":
                        ctrlcenter.motor_Manges.Motor_Set_Speed(ctrlcenter.Motor_BY_Z, int.Parse(FrmSoftKey.input));
                        break;

                    case "HighSet":
                        float HighValue;
                        bool success = float.TryParse((FrmSoftKey.input), out HighValue);
                        if (success)
                        {
                            if (HighValue > 0)
                            {
                                HighValue = -HighValue;
                            }
                            ctrlcenter.Motor_Set_Position_SJ_Z = (int)(HighValue * 1000);

                        }
                        break;
                    case "TempSet":
                        float TempValue;
                        bool success1 = float.TryParse((FrmSoftKey.input), out TempValue);
                        if (success1)
                        {
                            if (TempValue < 0)
                            {
                                TempValue = -TempValue;
                            }
                            ctrlcenter.Set_Temperature = TempValue;
                        }
                        break;

                    case "PressTimeSet":
                        float PressTimeValue;
                        bool success2 = float.TryParse((FrmSoftKey.input), out PressTimeValue);
                        if (success2)
                        {
                            if (PressTimeValue < 0)
                            {
                                PressTimeValue = -PressTimeValue;
                            }
                            ctrlcenter.Set_PushTmie = (int)(PressTimeValue * 1000);
                        }
                        break;
                    case "PressSet":
                        float PressValue;
                        bool success3 = float.TryParse((FrmSoftKey.input), out PressValue);
                        if (success3)
                        {
                            if (PressValue < 0)
                            {
                                PressValue = -PressValue;
                            }
                            ctrlcenter.Set_Pressure =(int)(PressValue * 100);
                        }
                        break;
                            default:
                            break;
                    }
                
                tb_temp.Focus();

            }
        }
        // 在窗体关闭时断开所有连接
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 取消所有任务
           ctrlcenter.StopAllTasks();
            //关闭加热
            ctrlcenter.io_Manages.IO_OutPut_Close(Definition.OUTPUT_5);
            //关闭网络端口
           ctrlcenter.tcp_Manages.Tcp_Client_AllClose();
        }
        //编历注册所有button
        private void RegisterButtons(Control parent)
        {
            foreach (Control item in parent.Controls)
            {
                if (item is Button)
                {
                    Button btn = item as Button;

                    btn.Click += new System.EventHandler(this.btn_Click);

                }
                else if (item.HasChildren) // 如果控件有子控件，则递归遍历
                {
                    RegisterButtons(item);
                }
            }
        }

        // 在窗体加载或你需要注册按钮事件的地方调用这个方法
        private void Form1_Load(object sender, EventArgs e)
        {
            RegisterButtons(this);
        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }
    }
}
