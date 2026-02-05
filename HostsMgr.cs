namespace hosts_mgr;

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
using System.Xml.Serialization;



// ================= 数据模型 =================
public class HostProfile
{
    public string Name { get; set; }
    public string Content { get; set; }
    public bool IsActive { get; set; }

    public HostProfile()
    {
        Name = "新配置";
        Content = "";
        IsActive = false;
    }
}

// ================= 窗口1：主窗口 (编辑器) =================
public class EditorForm : Form
{
    private List<HostProfile> profiles;
    private string configPath;

    private ListBox listMenu;
    private TextBox txtContent;
    private TextBox txtName;
    private ToolStrip toolBar;
    private string configDir;

    NotifyIcon trayIcon;

    public EditorForm()
    {
        InitConfigPath();  // 先初始化路径

        this.Text = "Hosts 管理器 (主界面)";
        this.Size = new Size(700, 500);
        this.StartPosition = FormStartPosition.CenterScreen;

        LoadData();
        InitUI();
        // --- 加入这一段：强制开启双缓冲 ---
        typeof(Control).GetProperty("DoubleBuffered",
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance)
            ?.SetValue(listMenu, true);
        InitTray(); // 初始化托盘
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // 如果是用户点击关闭 (而不是系统关机或任务管理器杀进程)
        if (e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true; // 取消真正的关闭
            Hide();     // 改为隐藏
            MiniForm mini = new MiniForm(profiles, this);
            mini.Show();
        }
        base.OnFormClosing(e);
    }

    private void InitConfigPath()
    {
        // Git 风格：C:\Users\用户名\.hostsmgr\
        string userHome = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        configDir = Path.Combine(userHome, ".hostsmgr");

        if (!Directory.Exists(configDir))
        {
            DirectoryInfo di = Directory.CreateDirectory(configDir);
            di.Attributes = FileAttributes.Directory | FileAttributes.Hidden;
        }

        configPath = Path.Combine(configDir, "profiles.xml");
    }

    private void InitTray()
    {
        trayIcon = new NotifyIcon();
        trayIcon.Text = "Hosts";
        // 🚀, 🌐, 🔒, 📝, 😈
        // trayIcon.Icon = CreateIconFromEmoji("📝");
        // 2. 设置图标（必须设置，否则看不见）
        trayIcon.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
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

    private void InitUI()
    {
        this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        // 工具栏
        toolBar = new ToolStrip();
        toolBar.Dock = DockStyle.Top;
        ToolStripButton btnAdd = new ToolStripButton("➕ 新建", null, OnAdd);
        ToolStripButton btnDel = new ToolStripButton("❌ 删除", null, OnDelete);
        ToolStripButton btnSave = new ToolStripButton("💾 保存", null, OnSave);
        ToolStripButton btnMini = new ToolStripButton("🚀 Mini 模式", null, OnSwitchToMini);
        btnMini.Alignment = ToolStripItemAlignment.Right;
        btnMini.Font = new Font(btnMini.Font, FontStyle.Bold);

        toolBar.Items.AddRange(new ToolStripItem[] { btnAdd, new ToolStripSeparator(), btnDel, new ToolStripSeparator(), btnSave, btnMini });

        // 分割容器
        SplitContainer split = new SplitContainer();
        split.Dock = DockStyle.Fill;
        split.FixedPanel = FixedPanel.Panel1;  // 固定左边面板
        split.SplitterDistance = 160;

        // 左边：配置列表
        listMenu = new ListBox();
        listMenu.Dock = DockStyle.Fill;
        listMenu.IntegralHeight = false;
        listMenu.BorderStyle = BorderStyle.FixedSingle;
        listMenu.Font = new Font("Microsoft YaHei", 12);
        listMenu.DrawMode = DrawMode.OwnerDrawFixed; // 开启自定义绘制模式
        listMenu.ItemHeight = 30; // 设置每一行的高度（40看起来很大气）

        // 1. 绘制逻辑：画名字 + 画 X
        listMenu.DrawItem += (s, e) =>
        {
            if (e.Index < 0) return;

            HostProfile p = listMenu.Items[e.Index] as HostProfile;
            if (p == null) return;

            e.DrawBackground(); // 画背景（处理选中色）
            Graphics g = e.Graphics;
            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            // A. 画激活状态的小圆点 (如果有的话)
            if (p.IsActive)
            {
                g.FillEllipse(Brushes.LimeGreen, e.Bounds.X + 6, e.Bounds.Y + 13, 8, 8);
            }

            // B. 画名字 (垂直居中)
            Brush textBrush = isSelected ? Brushes.White : new SolidBrush(Color.FromArgb(60, 60, 60));
            float textY = e.Bounds.Y + (e.Bounds.Height - g.MeasureString(p.Name, e.Font).Height) / 2;
            g.DrawString(p.Name, e.Font, textBrush, e.Bounds.X + 20, textY);

            // C. 画右侧的 X 按钮
            // 我们假设右侧 35 像素是 X 的点击区
            Rectangle xRect = new Rectangle(e.Bounds.Right - 30, e.Bounds.Y, 30, e.Bounds.Height);
            Color xColor = isSelected ? Color.White : Color.Gray;
            using (Pen pen = new Pen(xColor, 2))
            {
                // 画一个简单的 X 形状
                int padding = 11;
                g.DrawLine(pen, xRect.Left + padding, xRect.Top + padding, xRect.Right - padding, xRect.Bottom - padding);
                g.DrawLine(pen, xRect.Left + padding, xRect.Bottom - padding, xRect.Right + -padding, xRect.Top + padding);
            }

            e.DrawFocusRectangle();
        };

        // 2. 点击逻辑：判定是点到了行，还是点到了行里的 X
        listMenu.MouseDown += (s, e) =>
        {
            int index = listMenu.IndexFromPoint(e.Location);
            if (index < 0) return;

            // 获取这一行的矩形区域
            Rectangle itemRect = listMenu.GetItemRectangle(index);
            // 定义 X 按钮的判定区域 (右侧 35 像素)
            Rectangle xRect = new Rectangle(itemRect.Right - 35, itemRect.Y, 35, itemRect.Height);

            if (xRect.Contains(e.Location))
            {
                // 点到了 X：执行删除
                listMenu.SelectedIndex = index; // 先选中这一行
                PerformDeleteAction();          // 调用删除方法
            }
            else
            {
                // 点到了行其他位置：正常切换选中项（ListBox 默认行为会处理）
            }
        };
        listMenu.SelectedIndexChanged += OnSelectChange;
        listMenu.DoubleClick += OnListDoubleClick;  // 双击重命名
        split.Panel1.Controls.Add(listMenu);

        // 右边：上方名称 + 下方内容
        Panel rightPanel = new Panel();
        rightPanel.Dock = DockStyle.Fill;

        // 名称编辑区
        Panel namePanel = new Panel();
        namePanel.Dock = DockStyle.Top;
        namePanel.Height = 30;
        namePanel.Padding = new Padding(0, 3, 0, 3);

        Label lblName = new Label();
        lblName.Text = "名称：";
        lblName.AutoSize = true;
        lblName.Location = new Point(5, 7);

        txtName = new TextBox();
        txtName.Location = new Point(50, 4);
        txtName.Width = 200;
        txtName.TextChanged += OnNameChange;

        namePanel.Controls.Add(lblName);
        namePanel.Controls.Add(txtName);

        // 内容编辑区
        txtContent = new TextBox();
        txtContent.Dock = DockStyle.Fill;
        txtContent.Multiline = true;
        txtContent.ScrollBars = ScrollBars.Both;
        txtContent.Font = new Font("Consolas", 10);
        txtContent.TextChanged += OnContentChange;
        txtContent.AcceptsTab = true;

        rightPanel.Controls.Add(txtContent);
        rightPanel.Controls.Add(namePanel);  // 后加的在上面

        split.Panel2.Controls.Add(rightPanel);

        // 按正确顺序添加控件
        this.Controls.Add(split);
        this.Controls.Add(toolBar);

        RefreshList();
    }

    private void OnAdd(object sender, EventArgs e)
    {
        if (profiles.Count >= 10)
        {
            MessageBox.Show("免费版最多只能新建 10 个配置！\n", "数量限制");
            return;
        }
        // ========================
        HostProfile p = new HostProfile();
        p.Name = "配置 " + (profiles.Count + 1);
        p.Content = "# 127.0.0.1 example.com";
        profiles.Add(p);
        RefreshList();
        listMenu.SelectedIndex = profiles.Count - 1;
    }

    private void PerformDeleteAction()
    {
        HostProfile item = listMenu.SelectedItem as HostProfile;
        if (item != null)
        {
            // 弹出确认框时，Windows 窗口管理有时会引起闪烁
            if (MessageBox.Show($"确定删除 \"{item.Name}\" 吗？", "确认",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int oldIndex = listMenu.SelectedIndex;

                // 1. 从数据源移除
                profiles.Remove(item);

                // 2. 不要调用 RefreshList()，直接操作 UI 列表
                listMenu.BeginUpdate(); // 锁定界面，不让它乱跳
                listMenu.Items.Remove(item);

                // 3. 处理选中位置
                if (listMenu.Items.Count > 0)
                {
                    listMenu.SelectedIndex = Math.Min(oldIndex, listMenu.Items.Count - 1);
                }
                else
                {
                    txtName.Text = "";
                    txtContent.Text = "";
                }
                listMenu.EndUpdate(); // 解锁，一次性画完

                SaveData();
            }
        }
    }

    // 别忘了把工具栏的删除按钮事件也改一下，直接调用这个方法
    private void OnDelete(object sender, EventArgs e)
    {
        PerformDeleteAction();
    }

    private void OnDelete1(object sender, EventArgs e)
    {
        int index = listMenu.SelectedIndex; // 1. 记录删除前的索引
        HostProfile item = listMenu.SelectedItem as HostProfile;

        if (item != null)
        {
            if (MessageBox.Show("确定删除 \"" + item.Name + "\" 吗？", "确认",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                profiles.Remove(item);
                RefreshList();

                // 2. 如果列表还没删光，计算并设置新索引
                if (listMenu.Items.Count > 0)
                {
                    // 如果删的是最后一个，就选新的最后一个；否则索引保持不变（后面的项会自动顶上来）
                    listMenu.SelectedIndex = Math.Min(index, listMenu.Items.Count - 1);
                }
                else
                {
                    // 3. 列表删光了，清空右侧编辑区
                    txtContent.Text = "";
                    txtName.Text = "";
                }
            }
        }
    }

    private void OnSave(object sender, EventArgs e)
    {
        SaveData();
        MessageBox.Show("配置已保存！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void OnSwitchToMini(object sender, EventArgs e)
    {
        SaveData();
        this.Hide();
        MiniForm mini = new MiniForm(profiles, this);
        mini.Show();
    }

    private void OnSelectChange(object sender, EventArgs e)
    {
        HostProfile item = listMenu.SelectedItem as HostProfile;
        if (item != null)
        {
            txtName.Text = item.Name;
            txtContent.Text = item.Content;
        }
    }

    // 双击列表项重命名
    private void OnListDoubleClick(object sender, EventArgs e)
    {
        txtName.Focus();
        txtName.SelectAll();
    }

    // 名称修改
    private void OnNameChange(object sender, EventArgs e)
    {
        HostProfile item = listMenu.SelectedItem as HostProfile;
        if (item != null && txtName.Text != item.Name)
        {
            item.Name = txtName.Text;
            // 刷新显示但保持选中
            int idx = listMenu.SelectedIndex;
            RefreshList();
            if (idx >= 0 && idx < listMenu.Items.Count)
            {
                listMenu.SelectedIndex = idx;
            }
        }
    }

    private void OnContentChange(object sender, EventArgs e)
    {
        HostProfile item = listMenu.SelectedItem as HostProfile;
        if (item != null)
        {
            item.Content = txtContent.Text;
        }
    }

    private void RefreshList()
    {
        listMenu.BeginUpdate(); // 禁止重绘，防止闪烁
        listMenu.Items.Clear();
        foreach (var p in profiles)
        {
            listMenu.Items.Add(p);
        }
        listMenu.DisplayMember = "Name";
        listMenu.EndUpdate();
    }

    private void LoadData()
    {
        if (File.Exists(configPath))
        {
            try
            {
                XmlSerializer xs = new XmlSerializer(typeof(List<HostProfile>));
                using (StreamReader sr = new StreamReader(configPath))
                {
                    profiles = (List<HostProfile>)xs.Deserialize(sr);
                }
            }
            catch { profiles = new List<HostProfile>(); }
        }
        else { profiles = new List<HostProfile>(); }
    }

    public void SaveData()
    {
        try
        {
            XmlSerializer xs = new XmlSerializer(typeof(List<HostProfile>));
            using (StreamWriter sw = new StreamWriter(configPath))
            {
                xs.Serialize(sw, profiles);
            }
        }
        catch (Exception ex) { MessageBox.Show("保存失败: " + ex.Message); }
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
}

// ================= 窗口2：mini窗口 (Mini HUD)  =================
public class MiniForm : Form
{
    private List<HostProfile> profiles;
    private EditorForm parentForm;
    private string hostsPath;

    public MiniForm(List<HostProfile> data, EditorForm parent)
    {
        this.profiles = data;
        this.parentForm = parent;
        this.hostsPath = Path.Combine(Environment.SystemDirectory, @"drivers\etc\hosts");

        // 1. 基础样式
        this.Text = "Hosts HUD";
        this.FormBorderStyle = FormBorderStyle.None;
        this.TopMost = true;
        this.BackColor = Color.FromArgb(45, 45, 45); // 深灰色背景
        this.StartPosition = FormStartPosition.Manual;
        this.Location = new Point(Screen.PrimaryScreen.WorkingArea.Width - 220, 50);
        this.ShowInTaskbar = false;

        // 3. 标题栏 (可拖动)
        Label lblTitle = new Label();
        lblTitle.Text = ":  Mini Hosts  :  (右键菜单)";
        lblTitle.ForeColor = Color.DarkGray;
        lblTitle.Font = new Font("Microsoft YaHei", 8, FontStyle.Bold);
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Height = 25;
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        lblTitle.MouseDown += OnMouseDownDrag;
        lblTitle.Cursor = Cursors.SizeAll;
        this.Controls.Add(lblTitle);
        int titleHeight = 25; // 标题栏缩减
        int rowHeight = 22;   // 每行高度缩减
        this.Width = 160;     // 宽度也可以窄一点
        this.Height = titleHeight + (profiles.Count * rowHeight) + 5; // 总高度动态紧缩

        int y = titleHeight; // 从标题栏下方紧接着开始
        foreach (var p in profiles)
        {
            Panel row = new Panel();
            row.Size = new Size(this.Width - 10, rowHeight);
            row.Location = new Point(5, y);

            CheckBox cb = new CheckBox();
            cb.Text = p.Name;
            cb.ForeColor = p.IsActive ? Color.LimeGreen : Color.White;
            cb.Font = new Font("Microsoft YaHei", 8.5f, p.IsActive ? FontStyle.Bold : FontStyle.Regular);
            cb.AutoSize = true;
            cb.Location = new Point(3, 2); // 靠左靠上微调
            cb.Checked = p.IsActive;
            cb.Tag = p;
            cb.Cursor = Cursors.Hand;
            cb.CheckedChanged += OnToggle;

            row.Controls.Add(cb);
            this.Controls.Add(row);

            y += rowHeight;
        }

        // 5. 右键菜单
        ContextMenuStrip cm = new ContextMenuStrip();
        Image iconShow = SystemIcons.Information.ToBitmap();
        cm.Items.Add("显示主界面", iconShow, OnBackToEdit);
        cm.Items.Add("-");
        Image iconExit = SystemIcons.Error.ToBitmap();
        cm.Items.Add("退出程序", iconExit, OnExit);
        this.ContextMenuStrip = cm;

        // 6. 圆角效果
        this.Region = CreateRoundRegion(this.Width, this.Height, 10);
    }

    private System.Drawing.Region CreateRoundRegion(int w, int h, int r)
    {
        System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
        path.AddArc(0, 0, r, r, 180, 90);
        path.AddArc(w - r, 0, r, r, 270, 90);
        path.AddArc(w - r, h - r, r, r, 0, 90);
        path.AddArc(0, h - r, r, r, 90, 90);
        path.CloseAllFigures();
        return new System.Drawing.Region(path);
    }

    private void OnMouseDownDrag(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            ReleaseCapture();
            SendMessage(Handle, 0xA1, 0x2, 0);
        }
    }

    private void OnBackToEdit(object sender, EventArgs e)
    {
        this.Close();
        parentForm.Show();
    }

    private void OnExit(object sender, EventArgs e)
    {
        Application.Exit();
    }

    private void OnToggle(object sender, EventArgs e)
    {
        CheckBox cb = sender as CheckBox;
        HostProfile p = cb.Tag as HostProfile;
        p.IsActive = cb.Checked;
        cb.ForeColor = cb.Checked ? Color.LimeGreen : Color.White;
        cb.Font = new Font("Microsoft YaHei", 8.5f, cb.Checked ? FontStyle.Bold : FontStyle.Regular);
        ApplyHosts();
        parentForm.SaveData();
    }

    private void ApplyHosts()
    {
        try
        {
            string[] allLines = File.ReadAllLines(hostsPath);
            List<string> cleanLines = new List<string>();

            foreach (var line in allLines)
            {
                if (line.Trim() == "# === HostsMg By C# ===") break;
                cleanLines.Add(line);
            }

            using (StreamWriter sw = new StreamWriter(hostsPath))
            {
                foreach (var l in cleanLines) sw.WriteLine(l);
                sw.WriteLine("");
                sw.WriteLine("# === HostsMg By C# ===");
                sw.WriteLine("# 下面的内容由管理器自动生成，请勿手动修改");

                foreach (var p in profiles)
                {
                    if (p.IsActive)
                    {
                        sw.WriteLine("");
                        sw.WriteLine(string.Format("# --- {0} ---", p.Name));
                        sw.WriteLine(p.Content);
                    }
                }
            }
            Process.Start(new ProcessStartInfo("ipconfig", "/flushdns") { CreateNoWindow = true, UseShellExecute = false });
        }
        catch (Exception ex) { MessageBox.Show("写入失败: " + ex.Message); }
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    public static extern bool ReleaseCapture();
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
}
