using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

using System.Configuration;
using System.Collections.Specialized;

namespace IKS_LM_AI
{
    public partial class FormMain : Form
    {
        //public const bool isTest = true;
        public const bool isTest = false;

        public const int MAX_COIL_SIZE = 20;
        public const int MAX_PATH_SIZE = 256;

        public const int MAX_BUFFERCOUNT = 160;

        [Serializable, StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct s_ScanData
        {
            [MarshalAs(UnmanagedType.I4)]
            public Int32 bLaser_Welding;
            [MarshalAs(UnmanagedType.I4)]
            public Int32 bScanStrip;
            [MarshalAs(UnmanagedType.I4)]
            public Int32 bFindStripEdge;
            [MarshalAs(UnmanagedType.I4)]
            public Int32 ScanFindEndNum;
            [MarshalAs(UnmanagedType.U4)]
            public UInt32 m_dwStart;
        };

        [Serializable, StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct s_Coil_Head
        {
            [MarshalAs(UnmanagedType.U2)]
            public ushort nTC_Code;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nByteSize;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nSeq;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nPLC_Respense_Count;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nPLC_Connect_Count;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nPLC_Connected;
        };

        [Serializable, StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct s_Coil_Info
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = MAX_COIL_SIZE)]
            public string nEntryCoilID;
            [MarshalAs(UnmanagedType.R4)]
            public float nEntryThickn;
            [MarshalAs(UnmanagedType.R4)]
            public float nEntryWidth;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = MAX_COIL_SIZE)]
            public string nExitCoilID;
            [MarshalAs(UnmanagedType.R4)]
            public float nExitThickn;
            [MarshalAs(UnmanagedType.R4)]
            public float nExitWidth;

            [MarshalAs(UnmanagedType.U2)]
            public ushort nWeldSpeedPercent;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nOpMode;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nShootingMode;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nDigital;

            [MarshalAs(UnmanagedType.U2)]
            public ushort nWeldingON;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nBeamPoint_On;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nCarrPosDS;
            [MarshalAs(UnmanagedType.I2)]
            public short nActualPosition;

            [MarshalAs(UnmanagedType.R4)]
            public float nActualSpeed;

            [MarshalAs(UnmanagedType.U2)]
            public ushort nSpeedMode;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nWeldSpeed_mmpm;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nLaserBeamOn;
            //[MarshalAs(UnmanagedType.I2)] short nActualSpeed_Int;
            [MarshalAs(UnmanagedType.U2)]
            public ushort Spare1;//2024-11-21 추가

            [MarshalAs(UnmanagedType.R4)]
            public float nV1_Speed_Ref;
            [MarshalAs(UnmanagedType.R4)]
            public float nY1_Position_Actual;
            [MarshalAs(UnmanagedType.R4)]
            public float nY1_Speed_Actual;
            [MarshalAs(UnmanagedType.R4)]
            public float nY4_Position_Actual;
            [MarshalAs(UnmanagedType.R4)]
            public float nY4_Speed_Actual;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nEntry_Metrial_Code;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nExit_Metrial_Code;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nSpeedChangeSignal;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = MAX_COIL_SIZE)]
            public string nEntrySteelGrade;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = MAX_COIL_SIZE)]
            public string nExitSteelGrade;
            [MarshalAs(UnmanagedType.U2)]
            public ushort Spare2;//2024-11-21 추가
        };

        [Serializable, StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct s_CoilData
        {
            public s_Coil_Head nHead;
            public s_Coil_Info nCoil;

            [MarshalAs(UnmanagedType.U2)]
            public ushort nWeldSpeed_mmpm;

            [MarshalAs(UnmanagedType.U2)]
            public ushort nReWeld;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nWeld_Stop;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nAnnealingMode;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nLowCameraUSE;

            [MarshalAs(UnmanagedType.U2)]
            public ushort nSpare1;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nSpare2;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nSpare3;
        };

        [Serializable, StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct s_AI_Value
        {
            [MarshalAs(UnmanagedType.U2)]
            public ushort nGrab_Seq;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nGrab_BufMAX;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = MAX_PATH_SIZE)]
            public string nPath;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = MAX_PATH_SIZE)]
            public string nFile;
        };

        [Serializable, StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct s_AI_RxData
        {
            public s_Coil_Head nHead;
            public s_Coil_Info nCoil;

            [MarshalAs(UnmanagedType.U2)]
            public ushort nWeldSpeed_mmpm;

            [MarshalAs(UnmanagedType.U2)]
            public ushort nReWeld;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nWeld_Stop;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nAnnealingMode;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nLowCameraUSE;

            [MarshalAs(UnmanagedType.U2)]
            public ushort nSpare1;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nSpare2;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nSpare3;
            //----------------- 아래부분에 추가한다.-----------------

            [MarshalAs(UnmanagedType.U2)]
            public ushort nCameraFind;
            [MarshalAs(UnmanagedType.U2)]
            public ushort nCameraGrab;
            public s_ScanData nScanData;
            public s_AI_Value nAI;
        };

        [Serializable, StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct s_AI_ClassValue
        {
            /*
            [MarshalAs(UnmanagedType.U2)]
            public ushort nNum;

            [MarshalAs(UnmanagedType.U2)]
            public ushort nClassID;
            */

            [MarshalAs(UnmanagedType.R4)]
            public float nConfidences;//0~1
        }

        [Serializable, StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct s_AI_TxData
        {
            public s_AI_RxData nRxData;

            //AI -> LWM 사용하기 위한 변수...
            [MarshalAs(UnmanagedType.U2)]
            public ushort AI_Tx_Seq;//0~9999
            [MarshalAs(UnmanagedType.U2)]
            public ushort AI_Tx_Status;//0=None, 1=Ready, 2=Process, 3=Result
            [MarshalAs(UnmanagedType.U2)]
            public ushort AI_Tx_Result_num;//검사 횟수(코일 수량)
            [MarshalAs(UnmanagedType.U2)]
            public ushort AI_Tx_Result_ImgCount;//검사진행한 영상의 수량
            [MarshalAs(UnmanagedType.U2)]
            public ushort AI_Tx_Result_Int;//검사결과 0=None, 1=OK, 2=NG, 3=Fail(검사실패), 5=OK(Demo), 6=NG(Demo), 7=Fail(Demo)
            [MarshalAs(UnmanagedType.U2)]
            public ushort AI_Tx_Result_Percent;//검사결과(%) 0~100%
            [MarshalAs(UnmanagedType.U2)]
            public ushort AI_Tx_Result_NG_Count;//검사결과 NG의 발견된 수량
            [MarshalAs(UnmanagedType.U2)]
            public ushort AI_Tx_Result_OK_Count;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_BUFFERCOUNT)]
            public byte[] AI_Result_OK_NG;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_BUFFERCOUNT)]
            public float[] AI_Result_Confidences;
            //public s_AI_ClassValue[] AI_Result_Class;

            /*
            [MarshalAs(UnmanagedType.I8)]
            public long AI_Tx_Result_TimeStart;//검사 시작 시간
            [MarshalAs(UnmanagedType.I8)]
            public long AI_Tx_Result_TimeEnd;//검사 중료 시간
            */            
        };
        
        #region Variable declaration

        //public const int _TIMER_ELAPSED_MM_ = 10000;//10sec = 10*1000 = 10000
        public const int _TIMER_ELAPSED_MM_ = 1000;//1sec (시계표시)

        // Size of receive buffer.
        public const int BufferSize = 8192;
 
        // Receive buffer.받을 버퍼
        public byte[] buffer = new byte[BufferSize];
 
        // Received data string.
        private Socket mTCPServer_server; // Server Sokcet
        private Socket mTCPServer_newSocket;

        private System.Threading.Timer timer_ReSend;

        //출력용 delegate
        delegate void DelMsg(string strMsg);

        //IKS-SE-LWM 기본 설정 Port (2018-11-22) :: 이전에는 29000
        public int mTCP_Port = 27000;
        public string mLineName = "CVGL";
        public string mPath_LWM = @"Z:\";
        public string mPath_Image = @"Z:\";

        private s_AI_TxData mDataSend = new s_AI_TxData();
        private s_AI_RxData mDataReceive = new s_AI_RxData();

        #endregion

        public string mVersionInfo = "IKS-LM-AI Ver2.3.0 Build 24.12.18";
        //==== Version Information ==========================================
        //2.1.0  : 2024-12-12 (김동혁) : AI 적용, 기본 처리구현 완료
        //2.2.0  : 2024-12-13 09:30 (김동혁) : 초기실행시 DL Load 지연으로 Thread로 변경함.
        //2.3.0  : 2024-12-18 (김동혁) : Log 파일 저장 내용 수정, 화면에 시계표시
        //==== Version Information ==========================================
                
        public int gReceive_Seq = 0;
        public int gSendDataSize = 0;

        public int gSkip_Image_Cnt_Head = 4;
        public int gSkip_Image_Cnt_Tail = 4;

        public FormMain()
        {
            int thisID = System.Diagnostics.Process.GetCurrentProcess().Id; // 현재 기동한 프로그램 id 
            System.Diagnostics.Process[] p = System.Diagnostics.Process.GetProcessesByName(System.Diagnostics.Process.GetCurrentProcess().ProcessName);

            if (p.Length > 1)
            {
                for (int i = 0; i < p.Length; i++)
                {
                    if (p[i].Id != thisID) continue; // 프로그램명은 같은데 똑같은 친구가 있다면...
                    MessageBox.Show(System.Diagnostics.Process.GetCurrentProcess().ProcessName + " 프로그램이 이미 실행중입니다!", this.Text);
                    p[i].Kill(); // 프로그램명도 같고 프로그램 id가 같으면 프로세서 kill 하여 중복 실행을 방지
                }
            }

            CheckForIllegalCrossThreadCalls = false;

            InitializeComponent();

            //LogMsg.MaxLength = 2147483647;
            //ShowMsg.MaxLength = 2147483647;
            LogMsg.MaxLength = 65536;//1048576;
            ShowMsg.MaxLength = 65536;//1048576;
        }

        //public HDevelopExport gDL_Model_mem = new HDevelopExport();

        public Thread pthd_DL_Model = null;

        private void FormMain_Load(object sender, EventArgs e)
        {   
/*
#if DEBUG
            ShowMsg.Visible = true;
            LogMsg.Visible = true;

            mVersionInfo += " [DevelopmentMode]";
#else  //릴리즈 모드에서만 실행
            ShowMsg.Visible = false;
            LogMsg.Visible = false;

            mVersionInfo += " [UserMode]";
#endif
*/
            ShowMsg.Visible = true;
            LogMsg.Visible = true;

            mTCP_Port = IKS_LM_AI.Properties.Settings.Default.TCP_PORT;
            mLineName = IKS_LM_AI.Properties.Settings.Default.LineName.Trim();
            mPath_LWM = IKS_LM_AI.Properties.Settings.Default.Path_LWM.Trim();

            gSkip_Image_Cnt_Head = IKS_LM_AI.Properties.Settings.Default.Skip_Image_Cnt_Head;
            gSkip_Image_Cnt_Tail = IKS_LM_AI.Properties.Settings.Default.Skip_Image_Cnt_Tail;

            if (gSkip_Image_Cnt_Head < 0) gSkip_Image_Cnt_Head = 0;
            else if (gSkip_Image_Cnt_Head > 20) gSkip_Image_Cnt_Head = 20;

            if (gSkip_Image_Cnt_Tail < 0) gSkip_Image_Cnt_Tail = 0;
            else if (gSkip_Image_Cnt_Tail > 20) gSkip_Image_Cnt_Tail = 20;

            label_LineName.Text = mLineName;
            mVersionInfo += " [" + mLineName + "]";

            ((FormMain)sender).Text = mVersionInfo;

            gReceive_Seq = 0;

            /*
            mDataSend.AI_Result_Class = new s_AI_ClassValue[MAX_RESULT_ITEM_SIZE];            
            for (int i = 0; i < MAX_RESULT_ITEM_SIZE; i++ )
            {
                mDataSend.AI_Result_Class[i].nNum = (ushort)i;
                mDataSend.AI_Result_Class[i].nClassID = (ushort)(i % 2);
                mDataSend.AI_Result_Class[i].nConfidences = ((float)i) / (float)(MAX_RESULT_ITEM_SIZE);
            }
            Array.Clear(mDataSend.AI_Result_Class, 0, mDataSend.AI_Result_Class.Length);
            */

            mDataSend.AI_Result_OK_NG = new byte[MAX_BUFFERCOUNT];
            mDataSend.AI_Result_Confidences = new float[MAX_BUFFERCOUNT];
            Array.Clear(mDataSend.AI_Result_OK_NG, 0, mDataSend.AI_Result_OK_NG.Length);
            Array.Clear(mDataSend.AI_Result_Confidences, 0, mDataSend.AI_Result_Confidences.Length);

            int gSendDataSize = Marshal.SizeOf(mDataSend);//1486 byte


            Fn_Log_Appication_Line(DateTime.Now, Environment.NewLine + Environment.NewLine, false);
            Fn_Log_Appication_Save(DateTime.Now, "=======================================================================");
            Fn_Log_Appication_Save(DateTime.Now, string.Format("{0} >> Application :: Start", mVersionInfo));
            Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "()");
            Fn_Log_Appication_Save(DateTime.Now, "-----------------------------------------------------------------------");
            Fn_Log_Appication_Save(DateTime.Now, string.Format("LineName = {0}", mLineName));
            Fn_Log_Appication_Save(DateTime.Now, string.Format("TCP_Port = {0}", mTCP_Port));
            Fn_Log_Appication_Save(DateTime.Now, string.Format("LWM_Path = {0}", mPath_LWM));
            Fn_Log_Appication_Save(DateTime.Now, string.Format("SendDataSize = {0}", gSendDataSize));
            Fn_Log_Appication_Save(DateTime.Now, "=======================================================================");

            //========== Server Socket ======================
            Set_LED_Server(false);

            if (isTest != true)
            {
                SetLogMsg("Socket[TCP/IP Server] Loading....");
                mTCPServer_server = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                IPEndPoint iep = new IPEndPoint(IPAddress.Any, mTCP_Port);
                SetLogMsg("Socket[TCP/IP Server] Bind... IP:" + IPAddress.Any.ToString() + " Port:" + mTCP_Port.ToString());
                mTCPServer_server.Bind(iep);
                mTCPServer_server.Listen(10);
                mTCPServer_server.BeginAccept(new AsyncCallback(TCPServer_AcceptConn), mTCPServer_server);
                SetLogMsg("Socket[TCP/IP Server] Load End");
            }

            //화면 Label 초기화 ------------------------
            label_AI_Model_Load.Text = "";

            label_Coil_EntryID.Text = "";
            label_Coil_EntryThickn.Text = "";
            label_Coil_EntryWidth.Text = "";
            label_Coil_EntryMertialCode.Text = "";
            label_Coil_EntrySteelGrade.Text = "";
            label_Coil_ExitID.Text = "";
            label_Coil_ExitThickn.Text = "";
            label_Coil_ExitWidth.Text = "";
            label_Coil_ExitMertialCode.Text = "";
            label_Coil_ExitSteelGrade.Text = "";
            label_Coil_WeldingSpeed.Text = "";
            label_Image_Path.Text = "";
            label_Image_File.Text = "";


            label_ReWeld.BackColor = Color.Gray;
            label_Weld_Stop.BackColor = Color.Gray;
            label_AnnealingMode.BackColor = Color.Gray;
            label_LowCameraUSE.BackColor = Color.Gray;
            
            label_CameraFind.BackColor = Color.Gray;
            label_CameraFind.Text = "";

            label_bScanStrip.BackColor = Color.Gray;
            label_bScanStrip.Text = "";

            label_CameraGrab.BackColor = Color.Gray;
            label_CameraGrab.Text = "";

            label_Coil_WeldingON.BackColor = Color.Gray;
            label_Coil_WeldingON.Text = "";

            label_CarrPosDS.BackColor = Color.Gray;
            label_CarrPosDS.Text = "";

            label_AI_Status.BackColor = Color.Gray;
            label_AI_Status.Text = "";

            label_AI_Result_Int.Text = "";
            label_AI_Result_Int.BackColor = Color.Gray;

            label_bLaser_Welding.BackColor = Color.Gray;
            label_bFindStripEdge.BackColor = Color.Gray;

            label_ScanFindEndNum.Text = "";
            label_dwStart.Text = "";

            label_Grab_Seq.Text = "";
            label_Grab_BufMAX.Text = "";

            label_AI_Result_Seq.Text = "";
            label_AI_Result_Msg.Text = "";

            label_AI_Result_ImgCount.Text = "";

            label_Time_Now.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            //화면 Label 초기화 ------------------------
            
            //this.Invalidate();

            if (pthd_DL_Model == null)
            {
                pthd_DL_Model = new System.Threading.Thread(() => Fn_Thread_DL_Model());
                pthd_DL_Model.Start();
            }

            //string _msg = Fn_DL_Start();
            //SetShowMsg(_msg);
        }

        public void Fn_Thread_DL_Model()
        {
            Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "() :: Start");

            try
            {
                label_AI_Model_Load.Text = "AI Model Find Start";

                while (isDL_Model_Using == false)
                {
                    string _msg = Fn_DL_Start();
                    SetShowMsg(_msg);

                    Thread.Sleep(1000);
                }
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }

            Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "() :: End");
        }

        public byte[] StructureToByte(object obj)
        {
            //Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "()");

            try
            {
                int datasize = Marshal.SizeOf(obj);
                IntPtr buff = Marshal.AllocHGlobal(datasize);
                Marshal.StructureToPtr(obj, buff, true);
                byte[] data = new byte[datasize];
                Marshal.Copy(buff, data, 0, datasize);
                Marshal.FreeHGlobal(buff);
                return data;
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }

            return null;
        }

        public object ByteToStructure(byte[] data, Type type)
        {
            //Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "()");

            try
            {
                IntPtr buff = Marshal.AllocHGlobal(data.Length);
                Marshal.Copy(data, 0, buff, data.Length);
                object obj = Marshal.PtrToStructure(buff, type);
                Marshal.FreeHGlobal(buff);

                return obj;
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
            /*
            if (Marshal.SizeOf(obj) != data.Length)
                return null;
            else
                return obj;
            */

            return null;
        }

        protected void TCPServer_BeginAccept()
        {
            Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "()");

            try
            {
                mTCPServer_server.Close();
                SetLogMsg("Socket[TCP/IP Server] Close()");
                mTCPServer_server = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                IPEndPoint iep = new IPEndPoint(IPAddress.Any, mTCP_Port);
                SetLogMsg("Socket[TCP/IP Server] Bind... IP:" + IPAddress.Any.ToString() + " Port:" + mTCP_Port.ToString());
                mTCPServer_server.Bind(iep);
                mTCPServer_server.Listen(10);
                mTCPServer_server.BeginAccept(new AsyncCallback(TCPServer_AcceptConn), mTCPServer_server);
                SetLogMsg("Socket[TCP/IP Server] BeginAccept()");
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }

        protected void TCPServer_AcceptConn(IAsyncResult iar)
        {
            Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "()");

            try
            {
                Socket _oldserver = (Socket)iar.AsyncState;

                try
                {
                    mTCPServer_newSocket = _oldserver.EndAccept(iar);
                    SetLogMsg(mTCPServer_newSocket.RemoteEndPoint.ToString() + "의 연결 요청 수락");

                    Set_LED_Server(true);

                    /*
                    string strWelcome = "Server Massage :: Welcome to my server";
                    //string to byte
                    byte[] Message = Encoding.UTF8.GetBytes(strWelcome);

                    //핸드세이딩용. 안해도 무방하지만 해라
                    mTCPServer_newSocket.BeginSend(Message, 0, Message.Length, SocketFlags.None,
                        new AsyncCallback(TCPServer_SendData), mTCPServer_newSocket);
                    */

                    //리시브 활성화 중요!!! 리시브용 버퍼를 따로 사용해야합니다 혼용될경우 메세지 누락.
                    mTCPServer_newSocket.BeginReceive(buffer, 0, buffer.Length, SocketFlags.None,
                        new AsyncCallback(TCPServer_ReceiveData), mTCPServer_newSocket);
                }
                catch (Exception ex)
                {
                    Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);

                    Set_LED_Server(false);
                    _oldserver.Close();
                    mTCPServer_newSocket.Close();
                    SetLogMsg("TCPServer_AcceptConn :: Error >> Ex{" + ex.ToString() + "}");
                    //MessageBox.Show(ex.ToString());
                    //SetLogMsg("연결요청 대기중... Ex{" + ex.ToString() + "}");

                    //mTCPServer_server.BeginAccept(new AsyncCallback(TCPServer_AcceptConn), mTCPServer_server);
                    TCPServer_BeginAccept();
                }
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }        

        /*----------------------*
        * ##### CallBack :: SendCallback ##### *
        *----------------------*/
        private void TCPServer_SendData(IAsyncResult iar)
        {
            //Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "()");

            try
            {
                Socket handler = (Socket)iar.AsyncState;

                try
                {
                    // Complete sending the data to the remote device.
                    int sent = handler.EndSend(iar);

                    //Console.WriteLine("Sent {0} bytes to client.", sent);
                    //SetShowMsg("Sent {" + sent.ToString() + "} bytes to client.");

                    //handler.Shutdown(SocketShutdown.Both);
                    //handler.Close();
                }
                catch (Exception ex)
                {
                    Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);

                    Set_LED_Server(false);
                    handler.Close();
                    mTCPServer_newSocket.Close();
                    SetLogMsg("TCPServer_SendData :: Error >> Ex{" + ex.ToString() + "}");
                    //MessageBox.Show(ex.ToString());

                    //mTCPServer_server.BeginAccept(new AsyncCallback(TCPServer_AcceptConn), mTCPServer_server);
                    TCPServer_BeginAccept();
                }
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }

        /*----------------------*
        * ##### CallBack :: Receive ##### *
        *----------------------*/
        private void TCPServer_ReceiveData(IAsyncResult iar)
        {
            //Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "()");

            try
            {
                Socket _Client = (Socket)iar.AsyncState;
                //강제로 Client 종료시 프로그램 Die를 방지하기 위하여 try catch문을 사용
                try
                {
                    int nRecvSize = _Client.EndReceive(iar);

                    if (nRecvSize <= 0)
                    {
                        Set_LED_Server(false);

                        _Client.Close();
                        mTCPServer_newSocket.Close();
                        SetLogMsg("Waiting for a connection...");//SetLogMsg("연결요청 대기중...");
                        Console.WriteLine("Waiting for a connection...");

                        //mTCPServer_server.BeginAccept(new AsyncCallback(TCPServer_AcceptConn), mTCPServer_server);
                        TCPServer_BeginAccept();
                        return;
                    }
                    //string recvData = Encoding.UTF8.GetString(buffer, 0, nRecvSize);
                    //SetShowMsg("[받음]" + recvData);

                    //System.Diagnostics.StackFrame stackFrameForLine = new System.Diagnostics.StackFrame(0);
                    //stackFrameForLine.GetFileLineNumber()
                    s_AI_RxData tmpReceive = new s_AI_RxData();
                    tmpReceive = (s_AI_RxData)ByteToStructure(buffer, tmpReceive.GetType());

                    mDataSend.nRxData = tmpReceive;

                    if (gReceive_Seq < 9999) gReceive_Seq++;
                    else gReceive_Seq = 0;

                    if (mDataSend.AI_Tx_Seq < 9999) mDataSend.AI_Tx_Seq++;
                    else mDataSend.AI_Tx_Seq = 0;

                    //AI -------------------------------------------------------
                    if (mDataReceive.nScanData.bScanStrip == 0 && tmpReceive.nScanData.bScanStrip == 1)
                    {
                        label_AI_Status.BackColor = Color.Green;
                        label_AI_Status.Text = "Process";
                        mDataSend.AI_Tx_Status = 2;
                        //mDataSend.AI_Tx_Result_TimeStart = DateTime.Now.Ticks;

                        mDataSend.AI_Tx_Result_ImgCount = 0;
                        mDataSend.AI_Tx_Result_Int = 0;
                        mDataSend.AI_Tx_Result_Percent = 0;
                        mDataSend.AI_Tx_Result_NG_Count = 0;
                        mDataSend.AI_Tx_Result_OK_Count = 0;
                    }
                    else if (mDataReceive.nScanData.bScanStrip == 1 && tmpReceive.nScanData.bScanStrip == 0)
                    {
                        label_AI_Status.BackColor = Color.Green;
                        label_AI_Status.Text = "Process";
                        mDataSend.AI_Tx_Status = 2;                        
                    }
                    else if (mDataReceive.nScanData.bScanStrip == 1 && tmpReceive.nScanData.bScanStrip == 1)
                    {
                        label_AI_Status.BackColor = Color.Green;
                        label_AI_Status.Text = "Process";
                        mDataSend.AI_Tx_Status = 2;
                    }
                    else
                    {
                        label_AI_Status.BackColor = Color.Yellow;
                        label_AI_Status.Text = "Ready";
                        mDataSend.AI_Tx_Status = 1;//0=None, 1=Ready, 2=Process, 3=Result
                    }

                    //촬영완료, AI 처리 시작하자...
                    if (tmpReceive.nAI.nGrab_Seq > 0 && mDataReceive.nAI.nGrab_Seq != tmpReceive.nAI.nGrab_Seq)
                    {
                        //처음 접속하면 화면만 갱신
                        Show_Packet_Structure("Receive", tmpReceive);

                        //실제 용접 처리 하면 AI 처리함.
                        //if (mDataReceive.nAI.nGrab_Seq > 0)
                        {
                            bool isAI_Path = false;

                            try
                            {
                                //int nFIle_Count = 0;

                                mPath_Image = mPath_LWM + tmpReceive.nAI.nPath.Trim();

                                if (Directory.Exists(mPath_Image))
                                {
                                    /*
                                    try
                                    {
                                        //string[] nFIleList = Directory.GetFiles(mPath_Image, "*.bmp");
                                        string[] nFIleList = Directory.GetFiles(mPath_Image);

                                        nFIle_Count = nFIleList.Length;
                                    }
                                    catch (Exception ex)
                                    {
                                        Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                                    }
                                    */

                                    isAI_Path = true;
                                }
                                else
                                {
                                    isAI_Path = false;
                                }
                            }
                            catch (Exception ex)
                            {
                                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                            }

                            string nFileHead = "";

                            try
                            {
                                nFileHead = tmpReceive.nAI.nFile.Replace(tmpReceive.nAI.nPath, "");
                                nFileHead = nFileHead.Replace("\\", "");
                                nFileHead = nFileHead.Replace(".bin", "");
                            }
                            catch (Exception ex)
                            {
                                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                            }

                            //Fn_LWMtoDL_Process(mPath_Image, nFileHead, tmpReceive.nAI.nGrab_BufMAX);

                            mDataSend.AI_Tx_Result_Int = 0;
                            mDataSend.AI_Tx_Result_Percent = 0;
                            mDataSend.AI_Tx_Result_NG_Count = 0;
                            mDataSend.AI_Tx_Result_OK_Count = 0;

                            double nDL_Result_Check_dValue = 1;
                            byte nDL_Result_Check_OK_NG = 0;
                            int nDL_Result_DL_Count = 0;

                            double nDL_Result_d = 0;
                            int nDL_Result_id = 0;
                            string nDL_Result_name = "";
                            string _str_dl_msg = "";

                            if (isAI_Path == true)
                            {
                                Array.Clear(mDataSend.AI_Result_OK_NG, 0, mDataSend.AI_Result_OK_NG.Length);
                                Array.Clear(mDataSend.AI_Result_Confidences, 0, mDataSend.AI_Result_Confidences.Length);
                                /*
                                Array.Clear(mDataSend.AI_Result_Class, 0, mDataSend.AI_Result_Class.Length);
                                for (int i = 0; i < MAX_RESULT_ITEM_SIZE; i++)
                                {
                                    mDataSend.AI_Result_Class[i].nNum = (ushort)i;
                                    mDataSend.AI_Result_Class[i].nClassID = 0;
                                    mDataSend.AI_Result_Class[i].nConfidences = 0.0f;
                                }                                
                                */
                                for (int i = gSkip_Image_Cnt_Head; i < tmpReceive.nAI.nGrab_BufMAX - gSkip_Image_Cnt_Tail; i++)
                                {
                                    string _Imagefilename = string.Format("{0}\\{1}-{2}.bmp", mPath_Image, nFileHead, i.ToString("D3"));
                                    _str_dl_msg += Fn_DL_Process_One(mPath_Image, _Imagefilename, ref nDL_Result_d, ref nDL_Result_id, ref nDL_Result_name);

                                    nDL_Result_DL_Count++;

                                    if (nDL_Result_name.IndexOf("NG") >= 0)
                                    {
                                        mDataSend.AI_Tx_Result_NG_Count++;

                                        nDL_Result_Check_OK_NG = 2;//OK=1, NG=2
                                        if (nDL_Result_Check_dValue > (1 - nDL_Result_d))
                                        {
                                            nDL_Result_Check_dValue = 1 - nDL_Result_d;//OK일 확율만 적용한다.
                                        }
                                    }
                                    else if (nDL_Result_name.IndexOf("OK") >= 0)
                                    {
                                        mDataSend.AI_Tx_Result_OK_Count++;

                                        nDL_Result_Check_OK_NG = 1;//OK=1, NG=2
                                        if (nDL_Result_Check_dValue > nDL_Result_d)
                                        {
                                            nDL_Result_Check_dValue = nDL_Result_d;
                                        }
                                    }

                                    if (i >= 0 && i < MAX_BUFFERCOUNT)
                                    {
                                        mDataSend.AI_Result_OK_NG[i] = nDL_Result_Check_OK_NG;
                                        mDataSend.AI_Result_Confidences[i] = (float)nDL_Result_Check_dValue;

                                        if (nDL_Result_Check_OK_NG == 1)
                                        {
                                            _str_dl_msg += string.Format(" / Num={0} 판정={1}(OK) Confidences={2}", i, mDataSend.AI_Result_OK_NG[i], mDataSend.AI_Result_Confidences[i]);
                                        }
                                        else if (nDL_Result_Check_OK_NG == 2)
                                        {
                                            _str_dl_msg += string.Format(" / Num={0} 판정={1}(NG) Confidences={2}", i, mDataSend.AI_Result_OK_NG[i], mDataSend.AI_Result_Confidences[i]);
                                        }
                                        else
                                        {
                                            _str_dl_msg += string.Format(" / Num={0} 판정={1}(Fail) Confidences={2}", i, mDataSend.AI_Result_OK_NG[i], mDataSend.AI_Result_Confidences[i]);
                                        }

                                        /*
                                        mDataSend.AI_Result_Class[i].nNum = (ushort)i;
                                        mDataSend.AI_Result_Class[i].nClassID = (ushort)nDL_Result_id;
                                        mDataSend.AI_Result_Class[i].nConfidences = (float)nDL_Result_d;

                                        _str_dl_msg += string.Format(" / Num={0} ClassID={1} Confidences={2}", mDataSend.AI_Result_Class[i].nNum,
                                            mDataSend.AI_Result_Class[i].nClassID, mDataSend.AI_Result_Class[i].nConfidences);
                                        */
                                    }
                                }

                                if (mDataSend.AI_Tx_Result_NG_Count > 0)
                                {
                                    mDataSend.AI_Tx_Result_Int = 2;
                                }
                                else if (mDataSend.AI_Tx_Result_OK_Count > 0)
                                {
                                    mDataSend.AI_Tx_Result_Int = 1;
                                }
                                else
                                {
                                    mDataSend.AI_Tx_Result_Int = 3;
                                }

                                mDataSend.AI_Tx_Result_Percent = (ushort)(nDL_Result_Check_dValue * 100);
                            }

                            //Fn_Log_Appication_Save(DateTime.Now, _str_dl_msg);
                            SetShowMsg(_str_dl_msg);

                            //tmpReceive.nAI.nGrab_Seq;
                            //tmpReceive.nAI.nGrab_BufMAX;

                            label_AI_Status.BackColor = Color.Violet;
                            label_AI_Status.Text = "Result";

                            /*
                            Random tmpRand = new Random();
                            mDataSend.AI_Tx_Result_Int = (ushort)tmpRand.Next(5, 7);
                            mDataSend.AI_Tx_Result_Percent = (ushort)tmpRand.Next(1, 100);
                            mDataSend.AI_Tx_Result_NG_Count = (ushort)tmpRand.Next(1, 100);
                            */

                            //검사결과 0=None, 1=OK, 2=NG, 3=Fail(검사실패), 5=OK(Demo), 6=NG(Demo), 7=Fail(Demo)
                            string _str_Result = "None";
                            if (mDataSend.AI_Tx_Result_Int == 1)
                            {
                                _str_Result = "OK";
                                label_AI_Result_Int.Text = "OK";
                                label_AI_Result_Int.BackColor = Color.Green;
                            }
                            else if (mDataSend.AI_Tx_Result_Int == 2)
                            {
                                _str_Result = "NG";
                                label_AI_Result_Int.Text = "NG";
                                label_AI_Result_Int.BackColor = Color.Red;
                            }
                            else if (mDataSend.AI_Tx_Result_Int == 3)
                            {
                                _str_Result = "Fail";
                                label_AI_Result_Int.Text = "Fail";
                                label_AI_Result_Int.BackColor = Color.Red;
                            }
                            else if (mDataSend.AI_Tx_Result_Int == 5)
                            {
                                _str_Result = "OK(Demo)";
                                label_AI_Result_Int.Text = "OK(Demo)";
                                label_AI_Result_Int.BackColor = Color.Yellow;
                            }
                            else if (mDataSend.AI_Tx_Result_Int == 6)
                            {
                                _str_Result = "NG(Demo)";
                                label_AI_Result_Int.Text = "NG(Demo)";
                                label_AI_Result_Int.BackColor = Color.Yellow;
                            }
                            else if (mDataSend.AI_Tx_Result_Int == 7)
                            {
                                _str_Result = "Fail(Demo)";
                                label_AI_Result_Int.Text = "Fail(Demo)";
                                label_AI_Result_Int.BackColor = Color.Yellow;
                            }
                            else
                            {
                                _str_Result = "None";
                                label_AI_Result_Int.Text = "None";
                                label_AI_Result_Int.BackColor = Color.Gray;
                            }

                            label_AI_Status.BackColor = Color.Violet;

                            //검사 횟수(코일 수량)
                            if (mDataSend.AI_Tx_Result_num < 9999) mDataSend.AI_Tx_Result_num++;
                            else mDataSend.AI_Tx_Result_num = 1;

                            mDataSend.AI_Tx_Status = 3;
                            //mDataSend.AI_Tx_Result_TimeEnd = DateTime.Now.Ticks;

                            mDataSend.AI_Tx_Result_ImgCount = tmpReceive.nAI.nGrab_BufMAX;

                            label_AI_Result_ImgCount.Text = mDataSend.AI_Tx_Result_ImgCount.ToString();

                            string _str_Msg = string.Format("Seq({0}) Status({1}) num({2}) ImgCount({3}) 결과({4})({5}, {6}%) NG({7})+OK({8})={9} Images({10}) Skip({11},{12})",
                            mDataSend.AI_Tx_Seq,
                            mDataSend.AI_Tx_Status,
                            mDataSend.AI_Tx_Result_num,
                            mDataSend.AI_Tx_Result_ImgCount,
                            _str_Result,
                            mDataSend.AI_Tx_Result_Int,
                            mDataSend.AI_Tx_Result_Percent,
                            mDataSend.AI_Tx_Result_NG_Count, mDataSend.AI_Tx_Result_OK_Count, nDL_Result_DL_Count, tmpReceive.nAI.nGrab_BufMAX,
                            gSkip_Image_Cnt_Head, gSkip_Image_Cnt_Tail
                            );// mDataSend.AI_Tx_Result_TimeStart, mDataSend.AI_Tx_Result_TimeEnd, _str_Result);

                            label_AI_Result_Msg.Text = _str_Msg;

                            SetLogMsg(nFileHead + " " + _str_Msg);
                        }
                    }

                    string _str_Seq = string.Format("Seq({0})", mDataSend.AI_Tx_Seq);
                    label_AI_Result_Seq.Text = _str_Seq;

                    TCPServer_Write();//전송하기..
                    //AI -------------------------------------------------------
                    

                    mDataReceive = tmpReceive;

                    label_Receive_INC.Text = gReceive_Seq.ToString();

                    /*
                    if (mDataReceive.nTC_Code == TC_GET_CURRENT && mDataReceive.nTC_Kind == DEVICE_ITEM_NO)
                    {

                    }
                    else if (mDataReceive.nTC_Code == TC_GET_READ && mDataReceive.nTC_Kind == DEVICE_ITEM_NO)
                    {

                    }
                    else if (mDataReceive.nTC_Kind != DEVICE_ITEM_NO)
                    {
                        SetLogMsg("Device가 다릅니다. 프로그램을 사용할 수 없습니다.");
                    }
                    */

                    //주석 풀었음
                    _Client.BeginReceive(buffer, 0, buffer.Length, SocketFlags.None,
                        new AsyncCallback(TCPServer_ReceiveData), _Client);
                }
                catch (Exception ex)
                {
                    Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);

                    Set_LED_Server(false);
                    _Client.Close();
                    mTCPServer_newSocket.Close();
                    SetLogMsg("TCPServer_ReceiveData :: Error >> Ex{" + ex.ToString() + "}");
                    //MessageBox.Show(ex.ToString());

                    //mTCPServer_server.BeginAccept(new AsyncCallback(TCPServer_AcceptConn), mTCPServer_server);
                    TCPServer_BeginAccept();
                }
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }

        private void SetLogMsg(string _strMsg)
        {
            try
            {
                if (LogMsg.InvokeRequired)
                {
                    DelMsg _call = new DelMsg(SetLogMsg);
                    this.Invoke(_call, _strMsg);
                }
                else
                {
                    if (LogMsg.TextLength > LogMsg.MaxLength)
                    {
                        LogMsg.Text = "";
                    }

                    LogMsg.AppendText("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss(fff)") + "] " + _strMsg + "\n");
                    LogMsg.ScrollToCaret();

                    Fn_Log_Appication_Save(DateTime.Now, _strMsg);
                }
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }

        private void SetShowMsg(string _strMsg)
        {
            try
            {
                if (ShowMsg.InvokeRequired)
                {
                    DelMsg _call = new DelMsg(SetShowMsg);
                    this.Invoke(_call, _strMsg);
                }
                else
                {
                    if (ShowMsg.TextLength > ShowMsg.MaxLength)
                    {
                        ShowMsg.Text = "";
                    }

                    ShowMsg.AppendText("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss(fff)") + "] " + _strMsg + "\n\n");
                    ShowMsg.ScrollToCaret();

                    Fn_Log_Appication_Save(DateTime.Now, _strMsg);
                }
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }

        delegate void Ctr_Involk_Text(Control ctr, string text);
        delegate void Ctr_Involk_Enable(Control ctr, bool isEnable);

        public void SetText_Control(Control ctr, string txtValue)
        {
            try
            {
                if (ctr.InvokeRequired)
                {
                    Ctr_Involk_Text CI = new Ctr_Involk_Text(SetText_Control);
                    ctr.Invoke(CI, ctr, txtValue);
                }
                else
                {
                    ctr.Text = txtValue;
                }
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }

        public void SetEnable_Control(Control ctr, bool isValue)
        {
            try
            {
                if (ctr.InvokeRequired)
                {
                    Ctr_Involk_Enable CI = new Ctr_Involk_Enable(SetEnable_Control);
                    ctr.Invoke(CI, ctr, isValue);
                }
                else
                {
                    ctr.Enabled = isValue;
                }
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }

        public void Set_LED_Server(bool isConnect)
        {
            Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "()");

            try
            {
                if (isConnect == true)
                {
                    //SetText_Control(label_TCP_Info, "Press the IKS-SE-LWM Settings Key");
                    SetText_Control(lbl_TCPServer_Enable, "Connected");
                    PicBox_TCPServer_Enable.BackColor = Color.Green;
                    label_LWM_Connect.BackColor = Color.Green;

                    StartTimer(_TIMER_ELAPSED_MM_);
                }
                else
                {
                    SetText_Control(lbl_TCPServer_Enable, "Waiting");
                    PicBox_TCPServer_Enable.BackColor = Color.Gray;
                    label_LWM_Connect.BackColor = Color.Gray;

                    StopTimer();
                }
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }

        private void Show_Packet_byte(string msg, byte[] from)
        {
            Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "()");

            try
            {
                string stringbyte = msg + " :: Size(" + from.Length.ToString() + ") [";

                for (int i = 0; i < from.Length; i++)
                {
                    stringbyte += " " + from[i].ToString("X2");
                }

                stringbyte += " ]";

                SetShowMsg(stringbyte);
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }

        private void Show_Packet_Structure(string msg, s_AI_RxData from)
        {
            //Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "()");

            try
            {
                string strmsg = msg + " [";

                label_Coil_EntryID.Text = from.nCoil.nEntryCoilID.Trim();
                label_Coil_EntryThickn.Text = from.nCoil.nEntryThickn.ToString("F2") + " mm";
                label_Coil_EntryWidth.Text = from.nCoil.nEntryWidth.ToString("F0") + " mm";
                label_Coil_EntryMertialCode.Text = from.nCoil.nEntry_Metrial_Code.ToString();
                label_Coil_EntrySteelGrade.Text = from.nCoil.nEntrySteelGrade.ToString();

                label_Coil_ExitID.Text = from.nCoil.nExitCoilID.Trim();
                label_Coil_ExitThickn.Text = from.nCoil.nExitThickn.ToString("F2") + " mm";
                label_Coil_ExitWidth.Text = from.nCoil.nExitWidth.ToString("F0") + " mm";
                label_Coil_ExitMertialCode.Text = from.nCoil.nExit_Metrial_Code.ToString();
                label_Coil_ExitSteelGrade.Text = from.nCoil.nExitSteelGrade.ToString();

                label_Coil_WeldingSpeed.Text = (from.nCoil.nWeldSpeed_mmpm / 1000f).ToString("F2") + " mpm";

                label_Image_Path.Text = from.nAI.nPath.Trim();
                label_Image_File.Text = from.nAI.nFile.Trim();


                if (from.nReWeld == 1) label_ReWeld.BackColor = Color.Green;
                else label_ReWeld.BackColor = Color.Gray;

                if (from.nWeld_Stop == 1)
                {
                    label_Weld_Stop.BackColor = Color.Green;
                    //label_Weld_Stop.Text = "Weld Stop";
                }
                else
                {
                    label_Weld_Stop.BackColor = Color.Gray;
                    //label_Weld_Stop.Text = "Weld Stop";
                }

                if (from.nAnnealingMode == 1) label_AnnealingMode.BackColor = Color.Green;
                else label_AnnealingMode.BackColor = Color.Gray;

                if (from.nLowCameraUSE == 1) label_LowCameraUSE.BackColor = Color.Green;
                else label_LowCameraUSE.BackColor = Color.Gray;

                if (from.nCameraFind == 1)
                {
                    label_CameraFind.BackColor = Color.Green;
                    label_CameraFind.Text = "Camara 연결";
                }
                else
                {
                    label_CameraFind.BackColor = Color.Gray;
                    label_CameraFind.Text = "Camara 실패";
                }

                if (from.nScanData.bScanStrip == 1)
                {
                    label_bScanStrip.BackColor = Color.Green;
                    label_bScanStrip.Text = "Scanning";
                }
                else
                {
                    label_bScanStrip.BackColor = Color.Gray;
                    label_bScanStrip.Text = "Scan Ready";
                }

                if (from.nCameraGrab == 1)
                {
                    label_CameraGrab.BackColor = Color.Green;
                    label_CameraGrab.Text = "Grabbing";
                }
                else
                {
                    label_CameraGrab.BackColor = Color.Gray;
                    label_CameraGrab.Text = "Grab Ready";
                }

                if (from.nCoil.nWeldingON == 1)
                {
                    label_Coil_WeldingON.BackColor = Color.Green;
                    label_Coil_WeldingON.Text = "Weld Start";
                }
                else
                {
                    label_Coil_WeldingON.BackColor = Color.Gray;
                    label_Coil_WeldingON.Text = "Weld End";
                }

                if (from.nCoil.nCarrPosDS == 1)
                {
                    label_CarrPosDS.BackColor = Color.Green;
                    label_CarrPosDS.Text = "PosDS(ON)";
                }
                else
                {
                    label_CarrPosDS.BackColor = Color.Gray;
                    label_CarrPosDS.Text = "PosDS(OFF)";
                }

                if (from.nScanData.bLaser_Welding == 1) label_bLaser_Welding.BackColor = Color.Green;
                else label_bLaser_Welding.BackColor = Color.Gray;                

                if (from.nScanData.bFindStripEdge == 1) label_bFindStripEdge.BackColor = Color.Green;
                else label_bFindStripEdge.BackColor = Color.Gray;

                label_ScanFindEndNum.Text = from.nScanData.ScanFindEndNum.ToString();
                label_dwStart.Text = from.nScanData.m_dwStart.ToString();

                label_Grab_Seq.Text = from.nAI.nGrab_Seq.ToString();
                label_Grab_BufMAX.Text = from.nAI.nGrab_BufMAX.ToString();
                

                strmsg += string.Format("\n Head.nTC_Code            : {0}", from.nHead.nTC_Code);
                strmsg += string.Format("\n Head.nByteSize           : {0}", from.nHead.nByteSize);
                strmsg += string.Format("\n Head.nSeq                : {0}", from.nHead.nSeq);
                strmsg += string.Format("\n Head.nPLC_Respense_Count : {0}", from.nHead.nPLC_Respense_Count);
                strmsg += string.Format("\n Head.nPLC_Connect_Count  : {0}", from.nHead.nPLC_Connect_Count);
                strmsg += string.Format("\n Head.nPLC_Connected      : {0}", from.nHead.nPLC_Connected);

                strmsg += string.Format("\n Coil.nEntryCoilID        : {0}", from.nCoil.nEntryCoilID);
                strmsg += string.Format("\n Coil.nEntryThickn        : {0}", from.nCoil.nEntryThickn);
                strmsg += string.Format("\n Coil.nEntryWidth         : {0}", from.nCoil.nEntryWidth);
                strmsg += string.Format("\n Coil.nExitCoilID         : {0}", from.nCoil.nExitCoilID);
                strmsg += string.Format("\n Coil.nExitThickn         : {0}", from.nCoil.nExitThickn);
                strmsg += string.Format("\n Coil.nExitWidth          : {0}", from.nCoil.nExitWidth);
                strmsg += string.Format("\n Coil.nWeldSpeedPercent   : {0}", from.nCoil.nWeldSpeedPercent);
                strmsg += string.Format("\n Coil.nOpMode             : {0}", from.nCoil.nOpMode);
                strmsg += string.Format("\n Coil.nShootingMode       : {0}", from.nCoil.nShootingMode);
                strmsg += string.Format("\n Coil.nDigital            : {0}", from.nCoil.nDigital);
                strmsg += string.Format("\n Coil.nWeldingON          : {0}", from.nCoil.nWeldingON);
                strmsg += string.Format("\n Coil.nBeamPoint_On       : {0}", from.nCoil.nBeamPoint_On);
                strmsg += string.Format("\n Coil.nCarrPosDS          : {0}", from.nCoil.nCarrPosDS);
                strmsg += string.Format("\n Coil.nActualPosition     : {0}", from.nCoil.nActualPosition);
                strmsg += string.Format("\n Coil.nActualSpeed        : {0}", from.nCoil.nActualSpeed);
                strmsg += string.Format("\n Coil.nSpeedMode          : {0}", from.nCoil.nSpeedMode);
                strmsg += string.Format("\n Coil.nWeldSpeed_mmpm     : {0}", from.nCoil.nWeldSpeed_mmpm);
                strmsg += string.Format("\n Coil.nLaserBeamOn        : {0}", from.nCoil.nLaserBeamOn);
                strmsg += string.Format("\n Coil.Spare1              : {0}", from.nCoil.Spare1);
                strmsg += string.Format("\n Coil.nV1_Speed_Ref       : {0}", from.nCoil.nV1_Speed_Ref);
                strmsg += string.Format("\n Coil.nY1_Position_Actual : {0}", from.nCoil.nY1_Position_Actual);
                strmsg += string.Format("\n Coil.nY1_Speed_Actual    : {0}", from.nCoil.nY1_Speed_Actual);
                strmsg += string.Format("\n Coil.nY4_Position_Actual : {0}", from.nCoil.nY4_Position_Actual);
                strmsg += string.Format("\n Coil.nY4_Speed_Actual    : {0}", from.nCoil.nY4_Speed_Actual);
                strmsg += string.Format("\n Coil.nEntry_Metrial_Code : {0}", from.nCoil.nEntry_Metrial_Code);
                strmsg += string.Format("\n Coil.nExit_Metrial_Code  : {0}", from.nCoil.nExit_Metrial_Code);
                strmsg += string.Format("\n Coil.nSpeedChangeSignal  : {0}", from.nCoil.nSpeedChangeSignal);
                strmsg += string.Format("\n Coil.nEntrySteelGrade    : {0}", from.nCoil.nEntrySteelGrade);
                strmsg += string.Format("\n Coil.nExitSteelGrade     : {0}", from.nCoil.nExitSteelGrade);
                strmsg += string.Format("\n Coil.Spare2              : {0}", from.nCoil.Spare2);

                strmsg += string.Format("\n nWeldSpeed_mmpm : {0}", from.nWeldSpeed_mmpm);
                strmsg += string.Format("\n nReWeld         : {0}", from.nReWeld);
                strmsg += string.Format("\n nWeld_Stop      : {0}", from.nWeld_Stop);
                strmsg += string.Format("\n nAnnealingMode  : {0}", from.nAnnealingMode);
                strmsg += string.Format("\n nLowCameraUSE   : {0}", from.nLowCameraUSE);
                strmsg += string.Format("\n nSpare1         : {0}", from.nSpare1);
                strmsg += string.Format("\n nSpare2         : {0}", from.nSpare2);
                strmsg += string.Format("\n nSpare3         : {0}", from.nSpare3);

                strmsg += string.Format("\n nCameraFind     : {0}", from.nCameraFind);
                strmsg += string.Format("\n nCameraGrab     : {0}", from.nCameraGrab);

                strmsg += string.Format("\n ScanData.bLaser_Welding  : {0}", from.nScanData.bLaser_Welding);
                strmsg += string.Format("\n ScanData.bScanStrip      : {0}", from.nScanData.bScanStrip);
                strmsg += string.Format("\n ScanData.bFindStripEdge  : {0}", from.nScanData.bFindStripEdge);
                strmsg += string.Format("\n ScanData.ScanFindEndNum  : {0}", from.nScanData.ScanFindEndNum);
                strmsg += string.Format("\n ScanData.m_dwStart       : {0}", from.nScanData.m_dwStart);

                strmsg += string.Format("\n AI.nGrab_Seq    : {0}", from.nAI.nGrab_Seq);
                strmsg += string.Format("\n AI.nGrab_BufMAX : {0}", from.nAI.nGrab_BufMAX);
                strmsg += string.Format("\n AI.nPath        : {0}", from.nAI.nPath);
                strmsg += string.Format("\n AI.nFile        : {0}", from.nAI.nFile);


                strmsg += string.Format("\n Path_Image      : {0}", mPath_Image);//mPath_LWM + "\\" + from.nAI.nFile);
                
                strmsg += "\n]";
                SetShowMsg(strmsg);
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }

        private byte[] SettingsWriteData_Check()
        {
            Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "()");

            try
            {
                //mDataSend.nRxData = mDataReceive;
                //mDataSend.AI_Tx_Seq++;
                
                /*
                mDataSend.nTC_Code = TC_SET_WRITE;
                mDataSend.nTC_Kind = DEVICE_ITEM_NO;
                mDataSend.nByteSize = (UInt16)(Marshal.SizeOf((object)mDataSend) - 20);
                mDataSend.nINC++;
                */
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }

            return StructureToByte(mDataSend);
        }

        private void TCPServer_Write()
        {
            //Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "()");

            try
            {
                //byte[] bytes = SettingsWriteData_Check();
                //fs.Write(data, 0, data.Length - 1);

                byte[] bytes = StructureToByte(mDataSend);

                if (bytes == null)
                    return;

                if (bytes.Length > 0)
                {
                    try
                    {
                        if (mTCPServer_newSocket != null)
                        {
                            if (mTCPServer_newSocket.Connected == true)
                            {
                                //mTCPServer_newSocket.Send(bytes, 0, bytes.Length, 0);
                                mTCPServer_newSocket.BeginSend(bytes, 0, bytes.Length, SocketFlags.None,
                                    new AsyncCallback(TCPServer_SendData), mTCPServer_newSocket);


                                label_Send_INC.Text = mDataSend.AI_Tx_Seq.ToString();

                                //Show_Packet_byte("TX", bytes);
                            }
                            else
                            {
                                SetShowMsg("[TCP Server] Socket Not Connet");
                            }
                        }
                        else
                        {
                            SetShowMsg("[TCP Server] Socket Null");
                        }
                    }
                    catch (SocketException ce)
                    {
                        SetShowMsg(ce.ToString());
                        Diagnostics_Message(ce, System.Reflection.MethodBase.GetCurrentMethod().Name);
                    }
                }
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }
                        
        public void StartTimer(int dueTime)
        {
            Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "()");

            try
            {
                TimerCallback tc = new TimerCallback(TimerProc);
                timer_ReSend = new System.Threading.Timer(tc, null, 0, dueTime);
                //System.Threading.Timer t = new System.Threading.Timer(TimerProc);
                //t.Change(dueTime, 0);
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }

        public void StopTimer()
        {
            Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "()");

            try
            {
                if (timer_ReSend != null)
                {
                    timer_ReSend.Dispose();// 쓰레드 타이머 종료
                }
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }

        private void TimerProc(object state)
        {
            //Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "()");

            try
            {
                label_Time_Now.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "()");

            try
            {
                try
                {
                    isDL_Model_Using = false;

                    if (pthd_DL_Model != null)
                    {
                        pthd_DL_Model.Abort();
                        pthd_DL_Model = null;
                    }
                }
                catch (Exception ex)
                {
                    Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                }

                try
                {
                    StopTimer();

                    if (mTCPServer_server != null)
                    {
                        mTCPServer_server.Close();
                    }
                }
                catch (Exception ex)
                {
                    Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                }

                try
                {
                    //string _msg = gDL_Model_mem.Fn_Start();
                    Fn_DL_End();
                }
                catch (Exception ex)
                {
                    Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                }
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }

        public void Fn_LWMtoDL_Process(string nFilePath, string nFileHead, int nFIleCount)
        {
            Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "()");

            try
            {
                string _msg = Fn_DL_Process(nFilePath, nFileHead, nFIleCount);
                SetShowMsg(_msg);
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }

        private void button_DL_Test_Click(object sender, EventArgs e)
        {
            Fn_Log_Appication_Save(DateTime.Now, System.Reflection.MethodBase.GetCurrentMethod().Name + "()");

            try
            {
                Fn_LWMtoDL_Process(@"Z:\Welding\2024\12\12\20241212031640_BCH8268_BCH8212", "20241212031640_BCH8268_BCH8212", 52);
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }
    }
}
