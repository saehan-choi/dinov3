using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Diagnostics;

namespace IKS_LM_AI
{
    static class Program
    {
        /// <summary>
        /// 해당 응용 프로그램의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main()
        {
            string _strProName = Process.GetCurrentProcess().ProcessName;

            Process[] procs = Process.GetProcessesByName(_strProName);

            if (procs.Length > 1)
            {
                //중복실행 중입니다.
                MessageBox.Show(_strProName + " Duplicate execution." + System.Environment.NewLine + "Exit.", _strProName + " : Error Message");
                Application.Exit();
            }
            else
            {                
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new FormMain());
            }
        }
    }
}
