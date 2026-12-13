using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

static class Runner
{
    static int failed;
    static System.Windows.Forms.TextBox plain;
    static System.Windows.Forms.RichTextBox rich;
    static HashSet<string> cases = new HashSet<string>();
    static void Check(bool vni, string keys, string expected)
    {
        var engine=new Engine(vni);
        string result="";
        foreach (char c in keys) result=engine.Feed(c);
        if (!cases.Add((vni?"V":"T")+keys) && result==expected) return;
        if (result==expected) {
            WindowsInput.Replay(plain,vni,keys,expected);
            WindowsInput.Replay(rich,vni,keys,expected);
        }
        if (result!=expected && ++failed<50) Console.WriteLine("{0} {1}: {2} != {3}",vni?"V":"T",keys.Replace("\b","<BS>"),result,expected);
    }
    [STAThread] static int Main()
    {
        Console.OutputEncoding=Encoding.UTF8;
        plain=new System.Windows.Forms.TextBox();
        rich=new System.Windows.Forms.RichTextBox();
        Tones.Run(Check); Editing.Run(Check); Clusters.Run(Check);
        Check(false,"Tooi yeeu tieengs Vieetj!", "Tôi yêu tiếng Việt!");
        Check(false,"Nguyeenx Thij Thuyr", "Nguyễn Thị Thủy");
        Check(false,"ddawng kyss", "đăng kys");
        Check(false,"truowngf dduwowngf", "trường đường");
        Check(false,"khuyeens khichs", "khuyến khích");
        Check(false,"hoafng", "hoàng");
        Check(false,"ddaay laf moojt pheps thuwr.", "đây là một phép thử.");
        Check(true,"To6i ye6u tie61ng Vie6t5!", "Tôi yêu tiếng Việt!");
        Check(false,"cuuws ruouwj huouw muaw", "cứu rượu hươu mưa");
        Check(false,"thuowr thuowng thuwowng", "thuở thương thương");
        Check(false,"nguoiwf dduongwf", "người đường");
        Check(true,"ruou75 cuu71", "rượu cứu");
        Check(false,"quoocs nguwx", "quốc ngữ");
        Check(false,"gieengs quyeets", "giếng quyết");
        plain.Dispose(); rich.Dispose();
        using (var app=new Tray()) app.CheckMenu();
        Console.WriteLine("Distinct engine + Edit + RichEdit: {0}, failed: {1}",cases.Count,failed);
        var e=new Engine(false);
        const string sample="Nguyeenx";
        var watch=Stopwatch.StartNew();
        for (int i=0;i<25000;i++) { e.Reset(); foreach(char c in sample) e.Push(c); }
        Console.WriteLine("200000 engine keys: {0} ms",watch.ElapsedMilliseconds);
        return failed==0 && cases.Count>=500 ? 0 : 1;
    }
}
