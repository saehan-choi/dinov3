using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Collections;
using System.Collections.Concurrent;

using System.Diagnostics;
using System.IO;
using System.IO.Ports;

using System.Net;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading;

using System.Net.Sockets;
using System.Runtime.InteropServices.ComTypes;

using System.Runtime.CompilerServices;

namespace IKS_LM_AI
{
    public partial class FormMain
    {
        //private string XML_PATH = Application.StartupPath + "\\" + Application.ProductName + ".xml";
        public static string gTargetPath_Log = Application.ExecutablePath.Remove(Application.ExecutablePath.IndexOf("\\") + 1) + Application.ProductName + "_Log\\";
        public string gAppLogPath = gTargetPath_Log;// + Application.ProductName + "_Log\\";

        public void Diagnostics_Message(Exception ex, string FunctionName, [CallerLineNumber] int nlineNumber = 0, [CallerMemberName] string sMemberName = "")
        {
            //=========== 2017-05-16 :: Trace Message ===========================
            //StackTrace st = new StackTrace(ex, true);
            //StackFrame sf = st.GetFrame(st.FrameCount - 1);

            //string eMsg = "Error :: L(" + sf.GetFileLineNumber().ToString() + ") " + FunctionName + "() >> " + ex.Message;
            //string eMsg = "Error :: L(" + sf.GetFileLineNumber().ToString() + ") " + FunctionName + "() >> " + ex.ToString();
            string eMsg = "Error :: L(" + nlineNumber.ToString() + ") " + sMemberName + "() >> " + ex.ToString();

            Fn_Diagnostics_Save(DateTime.Now, "[Diagnostics_Message ]" + eMsg);

            System.Diagnostics.Trace.WriteLine(eMsg);

            //SetText_Control(ctr, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss(fff) ") + eMsg);
            SetText_Control(LogMsg, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss(fff) ") + eMsg);            
            //MessageBox.Show(eMsg);
            //=========== 2017-05-16 :: Trace Message ===========================
        }

        public void Fn_Diagnostics_Save(System.DateTime _LocalTime, string _str)
        {
            try
            {
                Fn_LogFolderCheck(_LocalTime);

                // public string gAppLogPath = gTargetPath_Log + Application.ProductName + "_Log\\"
                string mThreadAppLogFile = gAppLogPath + Application.ProductName + "_" + _LocalTime.ToString("yyyy-MM-dd") + ".log";
                Fn_LogFileSave(mThreadAppLogFile, _LocalTime.ToString("yyyy-MM-dd HH:mm:ss(fff) ") + _str);
            }
            catch (Exception ex)
            {
                //System.Diagnostics.Trace.WriteLine(ex);
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }

        private void Fn_LogFileSave(string path, string msg)
        {
            try
            {
                System.DateTime nSaveTime = DateTime.Now;

                FileStream fs = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Write);
                StreamWriter sw = new StreamWriter(fs);
                sw.WriteLine(msg);
                sw.Flush();
                sw.Close();
                fs.Close();

                /*
                System.DateTime nSaveTime = DateTime.Now;

                string _str = nSaveTime.ToString("yyyy-MM-dd HH:mm:ss") + "(" + nSaveTime.Millisecond.ToString("D3") + ")] " + msg;
                FileStream fs = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Write);
                StreamWriter sw = new StreamWriter(fs);
                sw.WriteLine(_str);
                sw.Flush();
                sw.Close();
                fs.Close();
                */
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }

        public void Fn_Log_Appication_Save(System.DateTime _LocalTime, string _str, [CallerLineNumber] int nlineNumber = 0, [CallerMemberName] string sMemberName = "")
        {
            try
            {
                Fn_LogFolderCheck(_LocalTime);

                string mThreadAppLogFile = gAppLogPath + Application.ProductName + "_" + _LocalTime.ToString("yyyy-MM-dd") + ".log";

                string eMsg = _LocalTime.ToString("yyyy-MM-dd HH:mm:ss(fff) ") + ":: L(" + nlineNumber.ToString() + ") " + sMemberName + "() >> " + _str;
                Fn_LogFileSave(mThreadAppLogFile, eMsg);

                //dh_LogFileSave(mThreadAppLogFile, _LocalTime.ToString("yyyy-MM-dd HH:mm:ss(fff) ") + _str);
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }

        public void Fn_Log_Appication_Line(System.DateTime _LocalTime, string _str, bool isTimeLog)
        {
            try
            {
                Fn_LogFolderCheck(_LocalTime);

                string mThreadAppLogFile = gAppLogPath + Application.ProductName + "_" + _LocalTime.ToString("yyyy-MM-dd") + ".log";

                if (isTimeLog) Fn_LogFileSave(mThreadAppLogFile, _LocalTime.ToString("yyyy-MM-dd HH:mm:ss(fff) ") + _str);
                else Fn_LogFileSave(mThreadAppLogFile, _str);
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }

        public void Fn_DirectoryFolderCheck(string nPath)
        {
            try
            {
                if (nPath != null)
                {
                    if (nPath.Length > 0)
                    {
                        if ((!System.IO.Directory.Exists(nPath))) System.IO.Directory.CreateDirectory(nPath);
                    }
                }
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                Fn_Log_Appication_Save(DateTime.Now, string.Format("{0} >> {1}", System.Reflection.MethodBase.GetCurrentMethod().Name, nPath));
            }
        }

        public void Fn_LogFolderCheck(DateTime nNow)
        {
            try
            {
                //gAppLogPath = gTargetPath_Log + Application.ProductName + "_Log\\";
                gAppLogPath = string.Format("{0}{1}\\{2}\\", gTargetPath_Log, nNow.ToString("yyyy"), nNow.ToString("MM"));

                Fn_DirectoryFolderCheck(gAppLogPath);
            }
            catch (Exception ex)
            {
                Diagnostics_Message(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
        }


    }
}
