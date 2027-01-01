using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal sealed partial class WindowsInput
{
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]
    static extern IntPtr SendMessage(IntPtr window,int message,IntPtr w,IntPtr l);

    // Replay only into our own hidden controls; never send test input to the user's desktop.
    internal static void Replay(TextBoxBase edit,bool vni,string keys,string expected,bool suggests)
    {
        if (Marshal.SizeOf(typeof(Input))!=(IntPtr.Size==8 ? 40 : 28)) throw new Exception("INPUT layout");
        edit.Text="";
        var e=new Engine(vni);
        foreach (char key in keys) {
            Input[] events=Handle(e,key,suggests);
            if (events!=null) events=Unselect(events,delegate { return edit.SelectionLength>0; });
            if (events!=null) foreach (Input sent in events) if (sent.payload.key.vk!=0 && sent.payload.key.scan==0) throw new Exception("Key sent without scan code");
            if (events==null) events=new Input[] { new Input { payload=new Payload { key="\b\r\t".IndexOf(key)>=0 ?
                new Keyboard { vk=key } : new Keyboard { scan=key } } } };
            foreach (Input input in events) {
                Keyboard k=input.payload.key;
                if ((k.flags&2)!=0) continue;
                int ch=k.vk!=0 ? k.vk : k.scan;
                if (k.vk==0 && (ch==13 || ch==9)) throw new Exception("Enter or Tab sent as text");
                if (k.vk!=0) SendMessage(edit.Handle,0x100,new IntPtr(ch),new IntPtr(0xE0001));
                SendMessage(edit.Handle,0x102,new IntPtr(ch),new IntPtr(1));
                if (k.vk!=0) SendMessage(edit.Handle,0x101,new IntPtr(ch),new IntPtr(unchecked((int)0xC00E0001)));
            }
        }
        if (edit.Text.Replace("\r\n","\n")!=expected.Replace("\r","\n")) throw new Exception(edit.GetType().Name+": "+keys+" => "+edit.Text.Replace("\r","<CR>").Replace("\n","<LF>")+" != "+expected);
    }
}
