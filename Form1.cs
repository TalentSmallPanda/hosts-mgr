namespace hosts_mgr;

using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel; // 只有这一行是为了 IContainer 那个变量加的，甚至不加也行
using System.Diagnostics; // 必须加这个



// 1. 去掉 partial 关键字（因为现在是完整的了）
// 2. 把所有代码放在一个 class 大括号里
public class Form1 : Form
{
    // ================== 变量定义区 ==================
    /// <summary>
    /// 存放非托管资源的容器（这是 Designer 自动生成的变量）
    /// </summary>
    private IContainer components = null;
    // 1. 定义托盘图标变量
    NotifyIcon trayIcon;

    // ================== 构造函数区 ==================
    public Form1()
    {
        InitializeComponent();
        InitTray(); // 初始化托盘
    }

    // ================== 资源释放区 ==================
    /// <summary>
    /// 清理所有正在使用的资源
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        // 千万别忘了叫老爸(Form)也清理一下它的东西
        base.Dispose(disposing);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // 如果是用户点击关闭 (而不是系统关机或任务管理器杀进程)
        if (e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true; // 取消真正的关闭
            Hide();     // 改为隐藏
        }
        base.OnFormClosing(e);
    }

    private void InitTray()
    {
        trayIcon = new NotifyIcon();
        trayIcon.Text = "Hosts";
        // 🚀, 🌐, 🔒, 📝, 😈
        // trayIcon.Icon = CreateIconFromEmoji("🌐");
        trayIcon.Icon = CreateEarthIcon();
        trayIcon.Visible = true;

        // 1. 双击显示
        trayIcon.MouseDoubleClick += (s, e) =>
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
        };

        // 1. 改用 ContextMenuStrip
        ContextMenuStrip menu = new ContextMenuStrip();

        // ================== 第一个选项：显示主界面 ==================
        // 图标用系统自带的“信息”图标 (蓝色的 i)，转成图片给菜单用
        Image iconShow = SystemIcons.Information.ToBitmap();

        menu.Items.Add("显示主界面", iconShow, (s, e) =>
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
        });

        // ================== 加个分割线 (逼格提升关键) ==================
        menu.Items.Add(new ToolStripSeparator());

        // ================== 第二个选项：退出程序 ==================
        // 图标用系统自带的“错误”图标 (红色的 X)，看起来像关闭
        Image iconExit = SystemIcons.Error.ToBitmap();

        menu.Items.Add("退出程序", iconExit, (s, e) =>
        {
            trayIcon.Visible = false;
            Application.Exit();
        });

        // 3. 绑定
        trayIcon.ContextMenuStrip = menu;

        // ======================================================
    }

    private void InitializeComponent()
    {
        Debug.WriteLine("程序运行到这里了...");
        Console.WriteLine("文本");
        // 1. 初始化容器
        components = new Container();

        // 2. 设置窗口基本属性
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Text = "Form2"; // 窗口标题

        Button btn = new Button();
        btn.Text = "点我试试";
        btn.Location = new Point(100, 50);

        // === 核心样式 ===
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0; // ⚡️ 去掉黑边框，看起来更干净
        btn.Font = new Font("Microsoft YaHei", 12, FontStyle.Bold);
        btn.BackColor = ColorTranslator.FromHtml("#FF5500");
        btn.ForeColor = Color.White;
        btn.Padding = new Padding(7);

        // === 关键：自动适应大小 ===
        btn.AutoSize = true;
        btn.Click += btn_click;

        Controls.Add(btn);
    }

    private void btn_click(object sender, EventArgs e)
    {
        Hide();
        // MessageBox.Show("yes");
    }

    private Icon CreateIconFromEmoji(string emoji)
    {
        // 1. 画布大小 (64x64)
        Bitmap bitmap = new Bitmap(64, 64);
        using (Graphics g = Graphics.FromImage(bitmap))
        {
            // 2. 稍微调小一点字体 (40 -> 36)
            Font font = new Font("Segoe UI Emoji", 36, FontStyle.Regular);

            // 3. 测量这个 Emoji 实际有多大
            SizeF size = g.MeasureString(emoji, font);

            // 4. 智能居中算法：(画布宽 - 文字宽) / 2
            float x = (64 - size.Width) / 2;
            float y = (64 - size.Height) / 2;

            // 5. 画上去
            g.DrawString(emoji, font, Brushes.White, new PointF(x, y));
        }
        return Icon.FromHandle(bitmap.GetHicon());
    }

    private Icon CreateEarthIcon()
    {
        // 创建 64x64 的画布
        Bitmap bitmap = new Bitmap(64, 64);
        using (Graphics g = Graphics.FromImage(bitmap))
        {
            // 开启抗锯齿，让圆圈平滑
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // 1. 画一个深蓝色的圆底 (海洋) 🌊
            // 颜色代码：#0078D7 (Win10 蓝)
            Color oceanColor = ColorTranslator.FromHtml("#0078D7");
            using (Brush brush = new SolidBrush(oceanColor))
            {
                g.FillEllipse(brush, 4, 4, 56, 56); // 留点边距
            }

            // 2. 画两条白色的线 (经纬线) 🌐
            using (Pen pen = new Pen(Color.White, 4)) // 线宽 4
            {
                // 横线 (赤道)
                g.DrawArc(pen, 4, 20, 56, 24, 0, 180); // 微微弯曲更有立体感
                                                       // 竖线 (本初子午线)
                g.DrawLine(pen, 32, 4, 32, 60);
            }
        }
        return Icon.FromHandle(bitmap.GetHicon());
    }
}