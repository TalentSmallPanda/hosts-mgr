namespace hosts_mgr;

using System.Drawing;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
using System.Xml.Serialization;
using System.Security.Principal;


static class Program
{
    [STAThread]
    static void Main()
    {
        if (!IsAdmin())
        {
            ProcessStartInfo proc = new ProcessStartInfo();
            proc.UseShellExecute = true;
            proc.WorkingDirectory = Environment.CurrentDirectory;
            proc.FileName = Application.ExecutablePath;
            proc.Verb = "runas";
            try { Process.Start(proc); } catch { }
            return;
        }

        // === 2. 这里开始加单例判断 ===
        bool isNewInstance;

        // "Global\\HostsMgr_Unique_ID" 是这个程序的唯一标识符
        // 如果系统里已经有了这个标识符，isNewInstance 就会变成 false
        using (Mutex mutex = new Mutex(true, "Global\\HostsMgr_Unique_ID", out isNewInstance))
        {
            if (!isNewInstance)
            {
                // 如果不是新实例（代表已经有一个在跑了），直接退出
                // 也可以在这里加个 MessageBox.Show("程序已经在运行了！");
                return;
            }

            // 如果是第一个运行的实例，才执行下面的代码
            ApplicationConfiguration.Initialize();
            // Application.EnableVisualStyles();
            // Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new EditorForm());
            // Application.Run(new Form1());
        }
        // ==============================
    }

    static bool IsAdmin()
    {
        WindowsIdentity id = WindowsIdentity.GetCurrent();
        WindowsPrincipal principal = new WindowsPrincipal(id);
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }
}