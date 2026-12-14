using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal sealed partial class WindowsInput : IDisposable
{
    delegate IntPtr Hook(int code, IntPtr message, IntPtr data);
    [StructLayout(LayoutKind.Sequential)] struct FocusInfo {
        public int size, flags;
        public IntPtr active, focus, capture, menu, move, caret;
        public int left,top,right,bottom;
    }
    [StructLayout(LayoutKind.Sequential)] struct Keyboard {
        public ushort vk, scan;
        public uint flags, time;
        public UIntPtr extra;
    }
    [StructLayout(LayoutKind.Sequential)] struct Mouse {
        public int x,y,data,flags,time;
        public UIntPtr extra;
    }
    [StructLayout(LayoutKind.Explicit)] struct Payload {
        [FieldOffset(0)] public Keyboard key;
        [FieldOffset(0)] public Mouse mouse;
    }
    [StructLayout(LayoutKind.Sequential)] struct Input { public int type; public Payload payload; }
    [DllImport("user32.dll", SetLastError=true)] static extern IntPtr SetWindowsHookEx(int id, Hook hook, IntPtr module, uint thread);
    [DllImport("kernel32.dll")] static extern IntPtr GetModuleHandle(string name);
    [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr hook);
    [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr hook,int code,IntPtr msg,IntPtr data);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
    [DllImport("user32.dll")] static extern short GetKeyState(int key);
    [DllImport("user32.dll")] static extern bool GetGUIThreadInfo(uint thread,ref FocusInfo info);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr hwnd,int index);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr hwnd,System.Text.StringBuilder name,int size);
    [DllImport("user32.dll")] static extern uint SendInput(uint count,Input[] input,int size);
    static readonly UIntPtr Tag=new UIntPtr(0x47564954u);
    readonly Hook keyboard, mouse;
    readonly Action toggle;
    IntPtr kh, mh, focus;
    bool chord;
    Engine engine = new Engine(false);
    public bool Enabled = true, Vni;
    public void Configure(bool enabled,bool vni)
    {
        Enabled=enabled; Vni=vni; engine=new Engine(vni); focus=IntPtr.Zero;
    }
    public WindowsInput(Action toggle)
    {
        this.toggle=toggle;
        keyboard=OnKey; mouse=OnMouse;
        IntPtr module=GetModuleHandle(null);
        kh=SetWindowsHookEx(13,keyboard,module,0);
        mh=SetWindowsHookEx(14,mouse,module,0);
        if (kh==IntPtr.Zero || mh==IntPtr.Zero) {
            Dispose(); throw new InvalidOperationException("Windows không cho phép bật bộ gõ.");
        }
    }
    public void Dispose()
    {
        if (kh!=IntPtr.Zero) UnhookWindowsHookEx(kh);
        if (mh!=IntPtr.Zero) UnhookWindowsHookEx(mh);
        kh=mh=IntPtr.Zero;
    }
    IntPtr OnMouse(int code,IntPtr msg,IntPtr data)
    {
        if (code>=0 && msg.ToInt32()!=0x200) engine.Reset();
        return CallNextHookEx(IntPtr.Zero,code,msg,data);
    }
    static bool Down(int vk) { return GetAsyncKeyState(vk)<0; }
    IntPtr OnKey(int code,IntPtr msg,IntPtr data)
    {
        if (code>=0) {
            int flags=Marshal.ReadInt32(data,8);
            if ((flags & 16)!=0) {
                if (Marshal.ReadIntPtr(data,16).ToInt64()!=(long)Tag.ToUInt64()) engine.Reset();
            } else {
                try { if (ProcessKey(Marshal.ReadInt32(data), (flags&128)!=0)) return new IntPtr(1); }
                catch (Exception) { engine.Reset(); chord=false; }
            }
        }
        return CallNextHookEx(IntPtr.Zero,code,msg,data);
    }
    static readonly int[] Punctuation = {186,187,188,189,190,191,192,219,220,221,222};
    static char Separator(int vk, bool shift)
    {
        if (vk==32) return ' ';
        if (shift && vk>=48 && vk<=57) return ")!@#$%^&*("[vk-48];
        int index = Array.IndexOf(Punctuation,vk);
        return index<0 ? '\0' : (shift ? ":+<_>?~{|}\"" : ";=,-./`[\\]'")[index];
    }
    bool ProcessKey(int vk,bool up)
    {
        bool shift=vk==160 || vk==161, ctrl=vk==162 || vk==163;
        if (shift || ctrl) {
            if (up && chord) { chord=false; toggle(); }
            else if (!up && (shift ? Down(17) : Down(16)) && !Down(18)) chord=true;
            if (ctrl) engine.Reset();
            return false;
        }
        if (up) return false;
        chord=false;
        if (!Enabled || Down(17) || Down(18) || Down(91) || Down(92)) { engine.Reset(); return false; }
        bool upper=Down(16);
        if (vk==8 && !upper) { engine.Push('\b'); return false; }
        bool typing = (vk>=65 && vk<=90) || (Vni && !upper && vk>=48 && vk<=57);
        char separator = typing ? '\0' : Separator(vk,upper);
        if (!typing && separator=='\0') { engine.Reset(); return false; }
        FocusInfo info=new FocusInfo {size=Marshal.SizeOf(typeof(FocusInfo))};
        if (!GetGUIThreadInfo(0,ref info) || info.focus==IntPtr.Zero) { engine.Reset(); return false; }
        if (focus!=info.focus) { engine.Reset(); focus=info.focus; }
        if ((GetWindowLong(focus,-16)&32)!=0) {
            var name=new System.Text.StringBuilder(128);
            GetClassName(focus,name,name.Capacity);
            if (name.ToString().IndexOf("edit",StringComparison.OrdinalIgnoreCase)>=0) { engine.Reset(); return false; }
        }
        char c=(char)vk;
        if (!(upper ^ ((GetKeyState(20)&1)!=0))) c=char.ToLowerInvariant(c);
        if (typing && engine.Word.Length>=32) engine.Reset();
        if (!typing) c=separator;
        string before=engine.Word, after=typing ? engine.Push(c) : engine.Boundary(c==' ')+c;
        if (before+c==after) return false;
        Input[] events=Replacement(before,after);
        if (events.Length==0) return true;
        uint sent=SendInput((uint)events.Length,events,Marshal.SizeOf(typeof(Input)));
        if (sent!=events.Length) engine.Reset();
        return sent!=0;
    }
    static Input[] Replacement(string before,string after)
    {
        int start=Common(before,after);
        Input[] events=new Input[2*(before.Length+after.Length-2*start)];
        int n=0;
        for (int j=start;j<before.Length;j++) Pair(events,ref n,8,0);
        for (int j=start;j<after.Length;j++) Pair(events,ref n,0,after[j]);
        return events;
    }
    internal static int Common(string before,string after)
    {
        int i=0;
        while (i<before.Length && i<after.Length && before[i]==after[i]) i++;
        return i;
    }
    static void Pair(Input[] events,ref int n,ushort vk,ushort scan)
    {
        for (uint up=0;up<=2;up+=2) {
            events[n].type=1;
            events[n++].payload.key=new Keyboard { vk=vk, scan=scan, extra=Tag, flags=(vk==0 ? 4u : 0u)|up };
        }
    }
}
