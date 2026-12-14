using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

[assembly: System.Reflection.AssemblyVersion("1.0.1.0")]
[assembly: System.Reflection.AssemblyInformationalVersion("1.0.1")]

internal sealed partial class Tray : ApplicationContext
{
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern bool DestroyIcon(IntPtr icon);
    static Icon Letter(string text,Color color)
    {
        using (var image=new Bitmap(32,32))
        using (var g=Graphics.FromImage(image))
        using (var font=new Font("Segoe UI",24,FontStyle.Bold,GraphicsUnit.Pixel))
        using (var format=new StringFormat { Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center }) {
            g.Clear(color);
            g.DrawString(text,font,Brushes.White,new RectangleF(0,0,32,32),format);
            IntPtr handle=image.GetHicon();
            try { return (Icon)Icon.FromHandle(handle).Clone(); }
            finally { DestroyIcon(handle); }
        }
    }
    readonly Icon vietnamese=Letter("V",Color.FromArgb(0,87,74)), english=Letter("E",Color.FromArgb(54,62,76));
    readonly NotifyIcon icon = new NotifyIcon();
    readonly ContextMenuStrip menu = new ContextMenuStrip();
    readonly ToolStripMenuItem active, telex, vni;
    readonly WindowsInput input;
    internal Tray()
    {
        input = new WindowsInput(Toggle);
        active = new ToolStripMenuItem("Gõ tiếng Việt (Ctrl+Shift)", null, delegate { Toggle(); });
        telex = new ToolStripMenuItem("Telex", null, delegate { Set(true,false); });
        vni = new ToolStripMenuItem("VNI", null, delegate { Set(true,true); });
        menu.Items.AddRange(new ToolStripItem[] { active, new ToolStripSeparator(), telex, vni, new ToolStripSeparator(),
            new ToolStripMenuItem("Thoát",null,delegate { ExitThread(); }) });
        icon.ContextMenuStrip=menu;
        icon.MouseClick+=delegate(object sender, MouseEventArgs e) { if (e.Button==MouseButtons.Left) Toggle(); };
        Set(true,false);
        icon.Visible=true;
    }
    void Toggle() { Set(!input.Enabled,input.Vni); }
    void Set(bool on,bool numeric)
    {
        input.Configure(on,numeric);
        active.Checked=on; telex.Checked=!numeric; vni.Checked=numeric;
        icon.Text="Gõ Việt: "+(on ? (numeric ? "VNI" : "Telex") : "Tiếng Anh")+" (Ctrl+Shift)";
        icon.Icon=on ? vietnamese : english;
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing) { input.Dispose(); icon.Visible=false; icon.Dispose(); menu.Dispose(); vietnamese.Dispose(); english.Dispose(); }
        base.Dispose(disposing);
    }
    [STAThread] static void Main()
    {
        bool first;
        using (var mutex=new Mutex(true,@"Local\GoViet.Desktop.1",out first)) {
            if (!first) return;
            Application.EnableVisualStyles();
            try { using (var app=new Tray()) Application.Run(app); }
            catch (InvalidOperationException e) { MessageBox.Show(e.Message,"Gõ Việt"); }
        }
    }
}
