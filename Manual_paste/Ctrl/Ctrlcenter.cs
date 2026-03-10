using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace Manual_paste
{
    internal class Ctrlcenter
    {
        //电机ID
        public int Motor_SJ_X = Definition.Ports[7].ID;  //正转向右，反转向左
        public int Motor_SJ_Z = Definition.Ports[4].ID; //正转向上，反转向下

        public int Motor_BY_Y = Definition.Ports[6].ID; //正转向后，反转向前
        public int Motor_BY_Z = Definition.Ports[5].ID; //正转向下，反转向上

        public bool thread_running1 = true; // 标志变量，控制线程是否继续运行
        public bool thread_running2 = true;//
        public bool thread_running3 = true;
        public bool thread_running4 = true;


        public bool _running1 = false; // 标志变量，控制循环是否继续运行
        public bool _running2 = false;
        public bool _running3 = false;
        public bool _running4 = false;

        public bool _motor_init = false;//电机初始化标志变量

        public bool _movedoneSJ_X = false;
        public bool _movedoneSJ_Z = false;
        public bool _movedoneBY_Y = false;
        public bool _movedoneBY_Z = false;

        public CancellationTokenSource _cancellationTokenSource1;
        public CancellationTokenSource _cancellationTokenSource2;
        public CancellationTokenSource _cancellationTokenSource3;
        public CancellationTokenSource _cancellationTokenSource4;

        public Tcp_Manages tcp_Manages;
        public IOmanages io_Manages;
        public Motor_Manges motor_Manges;
        public PressSensor pressSensor;
        public TempSensor tempSensor;

        public static byte[] StatusBuffer = new byte[32]; //i0输入buffer
        public static int Get_Pressure = 0; //压力buffer
       
        public static int Get_Temperature = 0; //温度buffer


        public  int Set_PushTmie = 0; //保压下压时间设定值
        public  int Set_Pressure = 0; //保压下压压力设定值
        public  float Set_Temperature = 0;       //加热条温度设定值


        public static int Motor_Get_SJ_X_Position = 0; //获取电机位置
        public static int Motor_Get_SJ_Z_Position = 0; //获取电机位置
        public static int Motor_Get_BY_Y_Position = 0; //获取电机位置
        public static int Motor_Get_BY_Z_Position = 0; //获取电机位置
       
        public  int Motor_Set_Position_SJ_X = 0; //设置位置单位
        public  int Motor_Set_Position_SJ_Z = 0; //设置位置单位 ,刷胶下压距离
        public  int Motor_Set_Position_BY_Y = 0; //设置位置单位
        public  int Motor_Set_Position_BY_Z = 0; //设置位置单位

        Task task1;
        Task task2;
        Task task3;
        Task task4;

        private static object _lock = new object();
        // UI 更新委托，现在接受端口号和数据
        private Action<int, string> updateUI;
        public Ctrlcenter(Action<int,string> updateUIAction)
        {
            //初始化一拖八串口服务器
            tcp_Manages = new Tcp_Manages();
            // 将 tcp_Manages 实例传递给 io_Manages，以便 SomeOtherClass 调用 tcp_Manages 的方法
            io_Manages = new IOmanages(tcp_Manages);

            pressSensor = new PressSensor(tcp_Manages);
            tempSensor = new TempSensor(tcp_Manages);
            motor_Manges = new Motor_Manges(tcp_Manages);

            updateUI = updateUIAction;

            //获取端口集合
            int numberOfPorts = Definition.Ports.Length;
            int[] ports = new int[numberOfPorts];
            
            for (int i = 0; i < numberOfPorts; i++)
            {
                ports[i] = Definition.Ports[i].PortNumber;
            }
            tcp_Manages.Tcp_Client_Init(Definition.RemoteHost, ports, updateUIAction);
           

        }
        public void Main_init()
        {
           

            io_Manages.IO_Input_Read_All();
            // 创建四个任务
            _cancellationTokenSource1 = new CancellationTokenSource();
            _cancellationTokenSource2 = new CancellationTokenSource();
            _cancellationTokenSource3 = new CancellationTokenSource();
            _cancellationTokenSource4 = new CancellationTokenSource();

             task1 = Task.Run(() => PerformWork1(_cancellationTokenSource1.Token));
             task2 = Task.Run(() => PerformWork2(_cancellationTokenSource2.Token));
             task3 = Task.Run(() => PerformWork3(_cancellationTokenSource3.Token));
             task4 = Task.Run(() => PerformWork4(_cancellationTokenSource4.Token));
            Motor_Program_init_();
           

            
            
        }
       

        public void Motor_Program_init_()
        {
            _motor_init = true;
            //全部失能
            motor_Manges.Motor_Disable(Motor_SJ_X);
            motor_Manges.Motor_Disable(Motor_SJ_Z);
            motor_Manges.Motor_Disable(Motor_BY_Y);
            motor_Manges.Motor_Disable(Motor_BY_Z);
            //刷胶X轴步进电机初始化 速度模式
            motor_Manges.Motor_Set_Mode(Motor_SJ_X, Definition.Motor7_mode_speed);
            motor_Manges.Motor_Set_Speed(Motor_SJ_X, 30);
            motor_Manges.Motor_Enable(Motor_SJ_X);

            //刷胶X轴步进电机初始化 位置模式
            //motor_Manges.Motor_Set_Mode(Motor_SJ_X, Definition.Motor7_mode_position);
            //motor_Manges.Motor_Run_Position(Motor_SJ_X, 0); //位置模式回零-零位还没设置先不用

            //刷胶Z轴伺服电机初始化 位置模式
            motor_Manges.Motor_Set_Mode(Motor_SJ_Z, Definition.Motor4_mode_position);
            motor_Manges.Motor_Run_Position(Motor_SJ_Z, 0); //位置模式回零

            //保压Y轴伺服电机初始化 位置模式
            motor_Manges.Motor_Set_Mode(Motor_BY_Y, Definition.Motor6_mode_position);
            motor_Manges.Motor_Run_Position(Motor_BY_Y, 0); //位置模式回零

            //保压Z轴伺服电机初始化 位置模式
            motor_Manges.Motor_Set_Mode(Motor_BY_Z, Definition.Motor5_mode_position);
            motor_Manges.Motor_Run_Position(Motor_BY_Z, 0); //位置模式回零

           
            //motor_Manges.Motor_Enable(Motor_SJ_Z);
            //motor_Manges.Motor_Enable(Motor_BY_Y);
            //motor_Manges.Motor_Enable(Motor_BY_Z);

            

        }
        public void TCP_Reconnect()
        {
            tcp_Manages.TcpClient_Reconect(Definition.Ports[0].ID);
            tcp_Manages.TcpClient_Reconect(Definition.Ports[1].ID);
            tcp_Manages.TcpClient_Reconect(Definition.Ports[2].ID);
            tcp_Manages.TcpClient_Reconect(Definition.Ports[3].ID);
            tcp_Manages.TcpClient_Reconect(Definition.Ports[4].ID);
            tcp_Manages.TcpClient_Reconect(Definition.Ports[5].ID);
            tcp_Manages.TcpClient_Reconect(Definition.Ports[6].ID);
            tcp_Manages.TcpClient_Reconect(Definition.Ports[7].ID);
        }

        private void PerformWork1(CancellationToken token)
        {
            int m1count = 0;
            // 根据任务ID执行不同的工作
            while (thread_running1)
            {
                Console.WriteLine("PerformWork1");
                token.ThrowIfCancellationRequested(); // 检查是否需要取消任务
                Running1(token);
                Task.Delay(20);
            }
        }
        private void PerformWork2(CancellationToken token)
        {
            int m2count = 0;

            // 根据任务ID执行不同的工作
            while (thread_running2)
            {
                Console.WriteLine("PerformWork2");
                token.ThrowIfCancellationRequested(); // 检查是否需要取消任务
                Running2(token);
                Task.Delay(20);
            }
        }

        private void  PerformWork3(CancellationToken token)
        {
            // 根据任务ID执行不同的工作
            while (thread_running3)
            {
                Console.WriteLine("PerformWork3");
                token.ThrowIfCancellationRequested(); // 检查是否需要取消任务
                if (true)
                {
                    pressSensor.ReadPressValue(); //读取压力传感器数据


                }
                if (true)
                {
                    motor_Manges.Motor_Get_Position(Motor_SJ_Z); //读取刷胶电机Z位置

                }
                if (true)
                { 
                    tempSensor.ReadTempValue();  //读取加热温度
                }
                if(_motor_init)
                {
                    //motor_Manges.Motor_Get_Position(Motor_SJ_Z); //读取电机位置
                    motor_Manges.Motor_Get_Position(Motor_BY_Y); //读取电机位置
                    motor_Manges.Motor_Get_Position(Motor_BY_Z); //读取电机位置
                    //motor_Manges.Motor_Get_Position(Motor_SJ_X); //读取电机位置
                    if(/*Motor_Get_SJ_X_Position==0 &&*/ Motor_Get_BY_Y_Position ==0 && Motor_Get_SJ_Z_Position ==0 && Motor_Get_BY_Z_Position ==0)
                    {
                        _motor_init = false;
                        Console.WriteLine("电机初始化完成");
                    }

                }
                Task.Delay(100,token).Wait();

            }
        }
        private  void PerformWork4(CancellationToken token)
        {
            int count = 0;
            int x0 = 1;
            // 根据任务ID执行不同的工作
            while (thread_running4)
            {
                Console.WriteLine("PerformWork4");
                token.ThrowIfCancellationRequested(); // 检查是否需要取消任务
                Task.Delay(100, token).Wait();
#if false

                if (StatusBuffer[Definition.SENSOR_0] == 0 &&x0 ==1)//急停
                {
                    x0 = 0;
                    motor_Manges.Motor_Stop(Motor_SJ_X);
                    motor_Manges.Motor_Stop(Motor_SJ_Z);
                    motor_Manges.Motor_Stop(Motor_BY_Y);
                    motor_Manges.Motor_Stop(Motor_BY_Z);

                    io_Manages.IO_OutPut_Open(Definition.OUTPUT_0);

                    _running1 = false;
                    _running2 = false;
                    _running3 = false;
                    // 取消任务
                    _cancellationTokenSource1.Cancel();
                    _cancellationTokenSource2.Cancel();
                    _cancellationTokenSource3.Cancel();

                    // 重置取消标记
                    _cancellationTokenSource1.Dispose();
                    _cancellationTokenSource2.Dispose();
                    _cancellationTokenSource3.Dispose();

                    _cancellationTokenSource1 = new CancellationTokenSource();
                    _cancellationTokenSource2 = new CancellationTokenSource();
                    _cancellationTokenSource3 = new CancellationTokenSource();
                   // await Task.Delay(100, token); // 等待一段时间，检查取消请求

                }
                else if (StatusBuffer[Definition.SENSOR_0] == 1 && x0 == 0)
                {
                    x0 = 1;
                    motor_Manges.Motor_UnStop(Motor_SJ_Z);
                    motor_Manges.Motor_UnStop(Motor_BY_Y);
                    motor_Manges.Motor_UnStop(Motor_BY_Z);
                    // 重新启动任务
                    Task.Run(() => PerformWork1(_cancellationTokenSource1.Token));
                    Task.Run(() => PerformWork2(_cancellationTokenSource2.Token));
                    Task.Run(() => PerformWork3(_cancellationTokenSource3.Token));
                    io_Manages.IO_OutPut_Close(Definition.OUTPUT_0);
                }
                else if (StatusBuffer[Definition.SENSOR_17] == 1 &&x0==1)
                {
                   
                    _running2 = true;//保压
                }
                else if (StatusBuffer[Definition.SENSOR_15] ==1&& x0==1 )
                {
                    _running1 = true;//刷胶
                }
#endif       

            }
        }

        public void Running1(CancellationToken token)
        {
            if (_running1 == true)
            {
                //motor_Manges.Motor_Backward(Motor_SJ_Z); //电机向下

                //while (StatusBuffer[Definition.SENSOR_4] == 0) //下传感器到位=1z轴电机转动完成
                //{
                //    token.ThrowIfCancellationRequested(); // 检查是否需要取消任务
                //}
                //motor_Manges.Motor_Stop(Motor_SJ_Z);
                motor_Manges.Motor_Run_Position(Motor_SJ_Z, Motor_Set_Position_SJ_Z); //位置模式向下
                while ( Motor_Get_SJ_Z_Position != Motor_Set_Position_SJ_Z)
                {
                    token.ThrowIfCancellationRequested(); // 检查是否需要取消任务
                }
               

                //刷胶X轴电机来回运动 
                //刷胶        
                io_Manages.IO_OutPut_Open(Definition.OUTPUT_3);

                motor_Manges.Motor_Forward(Motor_SJ_X);  //向右
                while (StatusBuffer[Definition.SENSOR_3] == 1)  //右侧传感器到位=0
                {
                    token.ThrowIfCancellationRequested(); // 检查是否需要取消任务
                }
                io_Manages.IO_OutPut_Close(Definition.OUTPUT_3);
                //刮胶              
                io_Manages.IO_OutPut_Open(Definition.OUTPUT_4);

                motor_Manges.Motor_Backward(Motor_SJ_X); //向左
                while (StatusBuffer[Definition.SENSOR_1] == 1) //左侧传感器到位=0
                {
                    token.ThrowIfCancellationRequested(); // 检查是否需要取消任务
                }
                motor_Manges.Motor_Stop(Motor_SJ_X);
                io_Manages.IO_OutPut_Close(Definition.OUTPUT_4);
               
                                //X轴动作完成

                //motor_Manges.Motor_Forward(Motor_SJ_Z);
               
                //while (StatusBuffer[Definition.SENSOR_6] == 0)  //上传感器到位=1
                //{
                //    token.ThrowIfCancellationRequested();
                //}
                motor_Manges.Motor_Run_Position(Motor_SJ_Z, 0); //位置模式回零
                while(Motor_Get_SJ_Z_Position != 0)
                {
                    token.ThrowIfCancellationRequested(); // 检查是否需要取消任务
                }
                
                
                Console.WriteLine("PerformWork1");
                _running1 = false;
            }
            else
            {
                token.ThrowIfCancellationRequested(); // 检查是否需要取消任务
                Task.Delay(100, token).Wait(); // 任务未启动时，定期检查取消请求
            }
        }
        public void Running2(CancellationToken token)
        {
            if (_running2 == true)
            {
                //保压
                motor_Manges.Motor_Backward(Motor_BY_Y); //向前
                while (StatusBuffer[Definition.SENSOR_12] == 1)
                {
                    token.ThrowIfCancellationRequested();
                }
                motor_Manges.Motor_Stop(Motor_BY_Y);
               

                motor_Manges.Motor_Forward(Motor_BY_Z);  //向下
                                                         //while (StatusBuffer[Definition.SENSOR_9] == 1) ;//光电传感器限位二选一
                
                while (Get_Pressure < Set_Pressure)
                {
                    token.ThrowIfCancellationRequested(); // 检查是否需要取消任务
                }

                //压力传感器限位二选一
                motor_Manges.Motor_Stop(Motor_BY_Z);
                 Task.Delay(Set_PushTmie,token).Wait(); // 等待任务完成

                motor_Manges.Motor_Backward(Motor_BY_Z); //向上
                while (StatusBuffer[Definition.SENSOR_11] == 1)
                {
                    token.ThrowIfCancellationRequested(); // 检查是否需要取消任务
                }
                motor_Manges.Motor_Stop(Motor_BY_Z);
                

                motor_Manges.Motor_Forward(Motor_BY_Y); //向后
                while (StatusBuffer[Definition.SENSOR_14] == 1)
                {
                    token.ThrowIfCancellationRequested(); // 检查是否需要取消任务
                }
                motor_Manges.Motor_Stop(Motor_BY_Y);
               



                Console.WriteLine("PerformWork2");
                
                _running2 = false;
            }
            else
            {
                token.ThrowIfCancellationRequested(); // 检查是否需要取消任务
                Task.Delay(100, token).Wait(); // 任务未启动时，定期检查取消请求
            }
        
        }
        public void StopAllTasks()
        {
            // 取消所有任务

            thread_running1 = false;
            thread_running2 = false;
            thread_running3 = false;
            thread_running4 = false;
            // 等待所有任务完成
            try
            {
                Task.WaitAll(task1, task2, task3, task4);
            }
            catch (AggregateException ae)
            {
                ae = ae.Flatten();
                foreach (var e in ae.InnerExceptions)
                {
                    if (e is TaskCanceledException)
                    {
                        // 处理任务取消的逻辑
                        Console.WriteLine($"任务已被取消{ae}");
                    }
                    else
                    {
                        // 处理其他类型的异常
                        Console.WriteLine($"发生异常: {e.Message}");
                    }
                }
            }
        }
        private int GetSensorStatus(int Sensornum)
        {
            //检测是否超出范围
            if (Sensornum < 1 || Sensornum > 32)
            {
                return -1;
            }
            // 根据传感器号获取对应状态
            lock (_lock)
            {
                return StatusBuffer[Sensornum - 1];
            }
        }

    }
}
