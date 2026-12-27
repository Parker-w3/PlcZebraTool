using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PlcZebraTool
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 未处理异常统一弹窗 + 记日志，避免程序直接闪退
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => HandleException(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => HandleException(e.ExceptionObject as Exception);
            TaskScheduler.UnobservedTaskException += (s, e) => { e.SetObserved(); HandleException(e.Exception); };

            Application.Run(new MainForm());
        }

        private static void HandleException(Exception ex)
        {
            if (ex == null) return;

            try
            {
                string dir = Path.Combine(Application.StartupPath, "logs");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                string file = Path.Combine(dir, "error.log");
                File.AppendAllText(file,
                    AppTime.Stamp() + "  " + ex + Environment.NewLine,
                    new UTF8Encoding(true));
            }
            catch { }

            MessageBox.Show("程序发生异常：\r\n\r\n" + ex.Message, "错误",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
