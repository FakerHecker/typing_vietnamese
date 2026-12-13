using System;

internal sealed partial class Tray
{
    internal void CheckMenu()
    {
        if (!icon.Visible || !active.Checked || !telex.Checked || vni.Checked) throw new Exception("Startup");
        active.PerformClick();
        if (input.Enabled || active.Checked || icon.Icon!=english) throw new Exception("English");
        vni.PerformClick();
        if (!input.Enabled || !input.Vni || !vni.Checked || icon.Icon!=vietnamese) throw new Exception("VNI");
        telex.PerformClick();
        if (!input.Enabled || input.Vni || !telex.Checked) throw new Exception("Telex");
        bool exited=false;
        ThreadExit+=delegate { exited=true; };
        menu.Items[menu.Items.Count-1].PerformClick();
        if (!exited) throw new Exception("Exit");
        Console.WriteLine("Hook install + tray menu: PASS");
    }
}
