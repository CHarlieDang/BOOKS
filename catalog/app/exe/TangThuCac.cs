// Cửa sổ điều khiển Tàng Thư Các: hai ô bấm chạy Mo-ke-sach.bat và Cap-nhat-danh-muc.bat.
// Biên dịch bằng csc.exe có sẵn trong Windows (C# 5) - chạy build-exe.bat.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

class Theme
{
    public Color Bg, Head, HeadInk, Ink, Btn, OnBtn, Panel, Gold;
    static Color C(string h) { return ColorTranslator.FromHtml(h); }
    // cùng bảng màu với catalog/app/web/template.html
    public static readonly Theme Moc = new Theme { Bg = C("#f5e9d3"), Head = C("#3a2419"), HeadInk = C("#fff3d6"), Ink = C("#2a1b12"), Btn = C("#6a3f28"), OnBtn = C("#fdf3df"), Panel = C("#ecdabb"), Gold = C("#b08a45") };
    public static readonly Theme Truc = new Theme { Bg = C("#f3f1e4"), Head = C("#e5d9b4"), HeadInk = C("#1b2619"), Ink = C("#1b2619"), Btn = C("#3f6650"), OnBtn = Color.White, Panel = C("#e6e9d6"), Gold = C("#9a8a4c") };
}

static class Ui
{
    public static float S = 1;  // tỉ lệ DPI
    public static int P(int v) { return (int)Math.Round(v * S); }
    static PrivateFontCollection fonts = new PrivateFontCollection();
    public static void LoadFonts(string dir)
    {
        foreach (var f in new[] { "400.ttf", "600.ttf" })
            try { fonts.AddFontFile(Path.Combine(dir, f)); } catch (Exception) { }  // thiếu chữ thì dùng Times
    }
    public static Font Font(float px, bool bold)
    {
        string want = bold ? "Playfair Display SemiBold" : "Playfair Display";
        foreach (var f in fonts.Families)
            if (f.Name == want) return new Font(f, px * S, FontStyle.Regular, GraphicsUnit.Pixel);
        return new Font("Times New Roman", px * S, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
    }
    public static GraphicsPath Round(Rectangle r, int radius)
    {
        int d = radius * 2;
        var p = new GraphicsPath();
        p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}

// Vẫn là Button (Tab, Enter, trình đọc màn hình dùng được), chỉ tự vẽ.
class Tile : Button
{
    public Theme T; public string Sub; public bool Primary; bool hover;
    public Tile() { SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true); Cursor = Cursors.Hand; }
    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(T.Bg);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        Color fill = Primary ? T.Btn : T.Panel, ink = Primary ? T.OnBtn : T.Ink;
        if (hover && Enabled) fill = ControlPaint.Light(fill, 0.15f);
        var r = new Rectangle(1, 1, Width - 3, Height - 3);
        using (var path = Ui.Round(r, Ui.P(14)))
        using (var b = new SolidBrush(fill))
        using (var pen = new Pen(T.Gold, Ui.P(Focused && ShowFocusCues ? 4 : 2))) { g.FillPath(b, path); g.DrawPath(pen, path); }
        r.Inflate(-Ui.P(6), -Ui.P(6));
        using (var path = Ui.Round(r, Ui.P(9)))
        using (var pen = new Pen(Color.FromArgb(120, T.Gold), 1)) g.DrawPath(pen, path);
        using (var brush = new SolidBrush(Enabled ? ink : Color.FromArgb(140, ink)))
        using (var big = Ui.Font(25, true))
        using (var small = Ui.Font(16, false))
        {
            float x = Ui.P(20), w = Width - Ui.P(32);
            var size = g.MeasureString(Text, big, (int)w);
            g.DrawString(Text, big, brush, new RectangleF(x, Ui.P(20), w, size.Height + 2));
            g.DrawString(Sub, small, brush, new RectangleF(x, Ui.P(24) + size.Height, w, Height - size.Height - Ui.P(30)));
        }
    }
}

class Header : Panel
{
    public Theme T;
    public Header() { DoubleBuffered = true; }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(T.Head);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        Bagua(g, Ui.P(72), Height / 2, Ui.P(92), T.Gold, T.Head);
        using (var b = new SolidBrush(T.HeadInk))
        using (var big = Ui.Font(34, true))
        using (var small = Ui.Font(17, false))
        {
            g.DrawString("Tàng Thư Các", big, b, Ui.P(138), Ui.P(26));
            g.DrawString("Chọn một ô để khai mở", small, b, Ui.P(142), Ui.P(78));
        }
    }
    static void Bagua(Graphics g, int cx, int cy, int size, Color c, Color bg)
    {
        var state = g.Save();
        g.TranslateTransform(cx, cy);
        g.ScaleTransform(size / 100f, size / 100f);
        int[] tri = { 7, 3, 2, 1, 0, 4, 5, 6 };  // bit = vạch liền
        using (var pen = new Pen(c, 3.4f))
        using (var fill = new SolidBrush(c))
        using (var back = new SolidBrush(bg))
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    float y = -46 + 6 * j;
                    if ((tri[i] & (1 << j)) != 0) g.DrawLine(pen, -11, y, 11, y);
                    else { g.DrawLine(pen, -11, y, -2, y); g.DrawLine(pen, 2, y, 11, y); }
                }
                g.RotateTransform(45);
            }
            g.FillPie(fill, -22, -22, 44, 44, -90, 180);
            g.FillEllipse(fill, -11, 0, 22, 22);
            g.FillEllipse(back, -11, -22, 22, 22);
            using (var ring = new Pen(c, 2)) g.DrawEllipse(ring, -22, -22, 44, 44);
        }
        g.Restore(state);
    }
}

class MainForm : Form
{
    const string Url = "http://localhost:8765/catalog/index.html";
    static readonly string Settings = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TangThuCac");
    readonly string exeDir = AppDomain.CurrentDomain.BaseDirectory;
    string catalog;      // thư mục catalog đang điều khiển
    bool shared;         // chạy từ bản .zip chia sẻ (exe nằm ngoài catalog)
    Theme theme;
    Header header = new Header();
    Tile open = new Tile { Text = "Tiến vào Tàng Thư Các", Sub = "Chào mừng bạn tới con đường tu đạo", Primary = true };
    Tile update = new Tile { Text = "Thu thập Kinh Thư", Sub = "Các hạ bấm vào đây để có thể khởi động pháp trận" };
    Label logTitle = new Label { Text = "Tiến trình hệ thống Tàng Thư Các", AutoSize = true };
    TextBox log = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, BorderStyle = BorderStyle.FixedSingle };
    Label status = new Label { AutoSize = true };
    LinkLabel mode = new LinkLabel { AutoSize = true };
    LinkLabel folder = new LinkLabel { AutoSize = true, Text = "Đổi thư mục sách" };
    LinkLabel python = new LinkLabel { AutoSize = true, Text = "Tải Python", Visible = false };
    NotifyIcon tray = new NotifyIcon { Text = "Tàng Thư Các" };
    Process server, job;
    bool quitting, told, noBooks;

    public MainForm()
    {
        Text = "Tàng Thư Các";
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        using (var g = CreateGraphics()) Ui.S = g.DpiX / 96f;
        ClientSize = new Size(Ui.P(640), Ui.P(600));
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        theme = ReadSetting("mode") == "truc" ? Theme.Truc : Theme.Moc;

        header.SetBounds(0, 0, Ui.P(640), Ui.P(132));
        open.SetBounds(Ui.P(24), Ui.P(152), Ui.P(288), Ui.P(150));
        update.SetBounds(Ui.P(328), Ui.P(152), Ui.P(288), Ui.P(150));
        logTitle.Location = new Point(Ui.P(22), Ui.P(318));
        log.SetBounds(Ui.P(24), Ui.P(346), Ui.P(592), Ui.P(196));
        status.Location = new Point(Ui.P(22), Ui.P(558));
        python.Location = new Point(Ui.P(230), Ui.P(558));
        folder.Location = new Point(Ui.P(320), Ui.P(558));
        mode.Location = new Point(Ui.P(490), Ui.P(558));
        Controls.AddRange(new Control[] { header, open, update, logTitle, log, status, python, folder, mode });

        var menu = new ContextMenuStrip();
        menu.Items.Add("Mở cửa sổ", null, delegate { ShowUp(); });
        menu.Items.Add("Tiến vào Tàng Thư Các", null, delegate { OpenShelf(); });
        menu.Items.Add("Thoát", null, delegate { quitting = true; Close(); });
        tray.ContextMenuStrip = menu;
        tray.Icon = Icon;
        tray.Visible = true;
        tray.DoubleClick += delegate { ShowUp(); };

        open.Click += delegate { OpenShelf(); };
        update.Click += delegate { if (Ready()) Update(null); };
        mode.LinkClicked += delegate { theme = theme == Theme.Moc ? Theme.Truc : Theme.Moc; SaveSetting("mode", theme == Theme.Truc ? "truc" : "moc"); Paint_(); };
        folder.LinkClicked += delegate
        {
            if (Running(server) || Running(job)) { Say("Hãy thoát kệ sách (chuột phải biểu tượng ở khay > Thoát) rồi mở lại để đổi thư mục."); return; }
            PickFolder();
        };
        python.LinkClicked += delegate { Process.Start("https://www.python.org/downloads/"); };
        FormClosing += OnClosing_;
        Shown += delegate { Start(); };
    }

    void Start()
    {
        shared = !File.Exists(Path.Combine(exeDir, "Mo-ke-sach.bat"));
        folder.Visible = shared;
        if (!shared) catalog = exeDir;
        else
        {
            var saved = ReadSetting("folder");
            if (saved != "" && Directory.Exists(saved)) Install(saved); else PickFolder();
        }
        Ui.LoadFonts(Path.Combine(catalog ?? Path.Combine(exeDir, "catalog"), @"app\assets\fonts"));
        Paint_();
    }

    void PickFolder()
    {
        using (var d = new FolderBrowserDialog { Description = "Chọn thư mục chứa sách (các thư mục con đánh số như 01.Toan, 02.Van)" })
        {
            if (d.ShowDialog(this) != DialogResult.OK) { if (catalog == null) Say("Chưa chọn thư mục sách."); return; }
            SaveSetting("folder", d.SelectedPath);
            Install(d.SelectedPath);
        }
    }

    // chép phần giao diện đi kèm exe vào <thư mục sách>\catalog (ghi đè để bản mới có hiệu lực)
    void Install(string books)
    {
        var from = Path.Combine(exeDir, "catalog");
        var to = Path.Combine(books, "catalog");
        try
        {
            if (!string.Equals(Path.GetFullPath(from), Path.GetFullPath(to), StringComparison.OrdinalIgnoreCase))
                foreach (var file in Directory.GetFiles(from, "*", SearchOption.AllDirectories))
                {
                    var target = Path.Combine(to, file.Substring(from.Length + 1));
                    Directory.CreateDirectory(Path.GetDirectoryName(target));
                    File.Copy(file, target, true);
                }
            catalog = to;
            Say("Thư mục sách: " + books);
        }
        catch (Exception e) { Say("Không chép được giao diện vào " + to + ": " + e.Message); }
    }

    bool Ready()
    {
        if (catalog == null) { PickFolder(); if (catalog == null) return false; }
        var p = Cmd("/d /c python -c \"import sys\"");
        try { p.Start(); p.StandardOutput.ReadToEnd(); p.StandardError.ReadToEnd(); p.WaitForExit(); }
        catch (Exception) { }
        bool ok = false;
        try { ok = p.ExitCode == 0; } catch (InvalidOperationException) { }
        python.Visible = !ok;
        // kệ sách đã dựng sẵn thì vẫn mở được khi không có Python
        if (!ok) Say("Chưa có Python trên máy. Bấm \"Tải Python\", khi cài nhớ tích \"Add python.exe to PATH\".");
        return ok || File.Exists(Path.Combine(catalog, "index.html"));
    }

    void OpenShelf()
    {
        if (Running(server)) { Process.Start(Url); return; }
        if (Running(job) || !Ready()) return;
        if (File.Exists(Path.Combine(catalog, "index.html"))) { Serve(); return; }
        Say("Lần đầu: đang dựng danh mục sách...");
        Update(delegate
        {
            if (File.Exists(Path.Combine(catalog, "index.html"))) Serve();
            else Say("Chưa dựng được danh mục nên chưa mở kệ sách.");
        });
    }

    void Update(Action then)
    {
        if (Running(job)) return;
        noBooks = false;
        job = Bat("Cap-nhat-danh-muc.bat", delegate
        {
            if (noBooks) Say("Không tìm thấy sách PDF. Đặt sách vào các thư mục con đánh số, ví dụ 01.Toan, 02.Van.");
            job = null; Status();
            if (then != null) then();
        });
        Status();
    }

    void Serve()
    {
        server = Bat("Mo-ke-sach.bat", delegate { server = null; Status(); });
        Status();
    }

    static ProcessStartInfo Info(string args)
    {
        var i = new ProcessStartInfo("cmd.exe", args)
        {
            UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8
        };
        i.EnvironmentVariables["TTC_AUTOSTOP"] = "1";
        return i;
    }
    static Process Cmd(string args) { return new Process { StartInfo = Info(args) }; }

    // chạy file .bat ẩn; "<nul" để lệnh pause trong .bat không treo
    Process Bat(string name, Action done)
    {
        var p = Cmd("/d /s /c \"\"" + Path.Combine(catalog, name) + "\" <nul\"");
        DataReceivedEventHandler line = delegate(object o, DataReceivedEventArgs e) { if (e.Data != null) Post(delegate { Line(e.Data); }); };
        p.OutputDataReceived += line;
        p.ErrorDataReceived += line;
        try { p.Start(); }
        catch (Exception e) { Say("Không chạy được " + name + ": " + e.Message); return null; }
        p.BeginOutputReadLine();
        p.BeginErrorReadLine();
        // server có thể để lại tiến trình con giữ ống ra, nên chờ tiến trình kết thúc trên luồng riêng
        new Thread(delegate() { p.WaitForExit(); Post(done); }) { IsBackground = true }.Start();
        return p;
    }

    void Line(string s)
    {
        if (s.Contains("Không tìm thấy sách")) noBooks = true;
        if (s.Trim() == "" || s.StartsWith("Press any key") || s.StartsWith("Keep this window")) return;
        if (s.StartsWith("Dang quet")) s = "Đang quét kệ sách...";
        else if (s.StartsWith("Dang cap nhat")) s = "Đang cập nhật danh mục...";
        else if (s.StartsWith("Lan dau:")) s = "Lần đầu: đang cài thư viện openpyxl và pypdf, cần mạng...";
        else if (s.StartsWith("Khong cai duoc")) s = "Không cài được thư viện. Kiểm tra mạng rồi chạy lại.";
        else if (s.StartsWith("Book shelf running at ")) s = "Kệ sách đang chạy tại " + s.Substring(22);
        else if (s.StartsWith("Port 8765 is busy")) s = "Kệ sách đã chạy sẵn, đang mở trình duyệt.";
        else if (s == "TTC_STOPPED") s = "Đã đóng hết tab kệ sách nên server tự tắt.";
        Say(s);
    }

    void Post(Action a) { if (!IsDisposed && IsHandleCreated) try { BeginInvoke(a); } catch (InvalidOperationException) { } }
    void Say(string s) { log.AppendText(s + Environment.NewLine); }
    static bool Running(Process p) { try { return p != null && !p.HasExited; } catch (InvalidOperationException) { return false; } }

    void Status()
    {
        update.Enabled = !Running(job);
        status.Text = Running(job) ? "● Đang cập nhật..." : Running(server) ? "● Đại đạo đang được mở" : "○ Server đã tắt";
    }

    void Paint_()
    {
        BackColor = theme.Bg;
        ForeColor = theme.Ink;
        header.T = open.T = update.T = theme;
        logTitle.Font = Ui.Font(17, true);
        status.Font = mode.Font = folder.Font = python.Font = Ui.Font(15, true);
        log.Font = new Font("Consolas", 14 * Ui.S, FontStyle.Bold, GraphicsUnit.Pixel);
        log.BackColor = theme.Panel; log.ForeColor = theme.Ink;
        foreach (var l in new[] { mode, folder, python }) { l.LinkColor = l.ActiveLinkColor = theme.Ink; l.UseCompatibleTextRendering = true; }
        logTitle.UseCompatibleTextRendering = status.UseCompatibleTextRendering = true;
        mode.Text = theme == Theme.Moc ? "Đổi sang Trúc Giản" : "Đổi sang Trầm Mộc";
        mode.Left = ClientSize.Width - mode.PreferredWidth - Ui.P(22);
        Status();
        Invalidate(true);
    }

    public void ShowUp() { Show(); WindowState = FormWindowState.Normal; Activate(); }

    void OnClosing_(object sender, FormClosingEventArgs e)
    {
        if (!quitting && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
            if (!told) tray.ShowBalloonTip(3000, "Tàng Thư Các", "Vẫn chạy ở khay hệ thống. Chuột phải để thoát.", ToolTipIcon.Info);
            told = true;
            return;
        }
        Kill(job); Kill(server);
        tray.Visible = false;
    }

    // tắt cả cây tiến trình: cmd -> powershell/python
    static void Kill(Process p)
    {
        if (!Running(p)) return;
        var k = Process.Start(new ProcessStartInfo("taskkill", "/T /F /PID " + p.Id) { CreateNoWindow = true, UseShellExecute = false });
        k.WaitForExit(5000);
    }

    static string ReadSetting(string name)
    {
        try { return File.ReadAllText(Path.Combine(Settings, name + ".txt")).Trim(); } catch (Exception) { return ""; }
    }
    static void SaveSetting(string name, string value)
    {
        try { Directory.CreateDirectory(Settings); File.WriteAllText(Path.Combine(Settings, name + ".txt"), value); } catch (Exception) { }
    }
}

static class Program
{
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

    [STAThread]
    static void Main()
    {
        bool first;
        // chỉ một bản chạy; bản thứ hai gọi cửa sổ đang có lên rồi thoát
        using (var show = new EventWaitHandle(false, EventResetMode.AutoReset, "TangThuCac.Show", out first))
        {
            if (!first) { show.Set(); return; }
            SetProcessDPIAware();
            Application.EnableVisualStyles();
            var form = new MainForm();
            var handle = form.Handle;
            ThreadPool.RegisterWaitForSingleObject(show, delegate { form.BeginInvoke(new Action(form.ShowUp)); }, null, -1, false);
            Application.Run(form);
        }
    }
}
