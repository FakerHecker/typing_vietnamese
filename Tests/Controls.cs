using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal sealed partial class WindowsInput
{
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]
    static extern IntPtr SendMessage(IntPtr window,int message,IntPtr w,IntPtr l);

    // Replay only into our own hidden controls; never send test input to the user's desktop.
    internal static void Replay(TextBoxBase edit,bool vni,string keys,string expected)
    {
        if (Marshal.SizeOf(typeof(Input))!=(IntPtr.Size==8 ? 40 : 28)) throw new Exception("INPUT layout");
        edit.Text="";
        var e=new Engine(vni);
        foreach (char key in keys) {
            string before=e.Word, after;
            if (char.IsLetter(key) || (vni && char.IsDigit(key))) after=e.Push(key);
            else {
                if (key=='\b') { e.Push(key); after=before+key; }
                else after=e.Boundary(key==' ')+key;
            }
            foreach (Input input in Replacement(before,after)) {
                Keyboard k=input.payload.key;
                if ((k.flags&2)!=0) continue;
                int ch=k.vk==8 ? 8 : k.scan;
                if (ch==8) SendMessage(edit.Handle,0x100,new IntPtr(8),new IntPtr(0xE0001));
                SendMessage(edit.Handle,0x102,new IntPtr(ch),new IntPtr(1));
                if (ch==8) SendMessage(edit.Handle,0x101,new IntPtr(8),new IntPtr(unchecked((int)0xC00E0001)));
            }
        }
        if (edit.Text!=expected) throw new Exception(edit.GetType().Name+": "+keys+" => "+edit.Text+" != "+expected);
    }
}
