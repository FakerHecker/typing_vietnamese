using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

static class Runner
{
    static int failed;
    static bool sampled;
    static System.Windows.Forms.TextBox plain;
    static System.Windows.Forms.RichTextBox rich;
    static HashSet<string> cases = new HashSet<string>();
    static void Check(bool vni, string keys, string expected)
    {
        var engine=new Engine(vni);
        string result="";
        foreach (char c in keys) result=engine.Feed(c);
        if (!cases.Add((vni?"V":"T")+keys) && result==expected) return;
        if (result==expected && (!sampled || cases.Count%20==0)) {
            WindowsInput.Replay(plain,vni,keys,expected,false);
            WindowsInput.Replay(rich,vni,keys,expected,true);
        }
        if (result!=expected && ++failed<50) Console.WriteLine("{0} {1}: {2} != {3}",vni?"V":"T",keys.Replace("\b","<BS>").Replace("\r","<CR>"),result,expected);
    }
    // Real controls take about 2 ms per case, so generated cases replay one in twenty.
    static void CheckSampled(bool vni, string keys, string expected)
    {
        sampled=true;
        Check(vni,keys,expected);
        sampled=false;
    }
    [STAThread] static int Main()
    {
        Console.OutputEncoding=Encoding.UTF8;
        plain=new System.Windows.Forms.TextBox { Multiline=true };
        rich=new System.Windows.Forms.RichTextBox();
        using (var limited=new System.Windows.Forms.TextBox { MaxLength=2 }) {
            bool web=WindowsInput.Suggests("Chrome_RenderWidgetHostHWND");
            WindowsInput.Replay(limited,true,"ma6","mâ",web);
            WindowsInput.Replay(limited,false," dd"," đ",web);
            if (!WindowsInput.IsAddressBar("OmniboxViewViews","") || WindowsInput.IsAddressBar("","box")) throw new Exception("Address bar only");
            using (var field=new System.Windows.Forms.TextBox()) {
                // A page field that selects the rest of a suggestion must not swallow the Backspace.
                int length=0;
                field.TextChanged+=delegate {
                    string typed=field.Text;
                    bool grew=typed.Length>length; length=typed.Length;
                    if (grew && (typed=="t" || typed=="te")) { field.Text="teen"; field.Select(typed.Length,4-typed.Length); }
                };
                WindowsInput.Replay(field,false,"teen","tên",false);
            }
            if (!WindowsInput.Suggests("Chrome_WidgetWin_1")) throw new Exception("Address bar suggestions");
        }
        Syllables.Run(CheckSampled); Tones.Run(Check); Editing.Run(Check); Clusters.Run(Check);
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
