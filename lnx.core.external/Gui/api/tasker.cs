using System;
using Sys = Cosmos.Kernel.System;
using System.IO;
using Cosmos.Kernel.System.Storage;

using Cosmos.Network.Telnet;
using Cosmos.Kernel.System.FileSystem.Fat;
using Cosmos.Kernel.HAL.DriverKit;
using Cosmos.Kernel.System.Sessions;
using Cosmos.Kernel.System;
using Cosmos.Kernel.HAL.Devices;
using Cosmos.Kernel.System.Diagnostics;

using lnkrnl;
using System.Runtime.InteropServices;
using Cosmos.Executable.Lua;
using Mono.Cecil;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using System.IO;
using Cosmos.Kernel.System.FileSystem;
using Cosmos.Kernel.HAL.Devices.Storage;
using Cosmos.Kernel.System.Input.Layouts;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Numerics;
using Cosmos.Kernel.System.Input;
namespace lnkrnl.win.gui;
//u
public class Tasking
{
    public static List<MultiTasker> tasks = new List<MultiTasker>();
    public static void TryCallAll()
    {
        foreach(MultiTasker task in tasks)
        {
            task.Execute();
        }
    }
}
public class MultiTasker
{
    public string Name {get;set;}
    public bool Open = false;
    public Action MainWindow {get;set;}
    
    public MultiTasker(Action wind,string name = "Dummy string")
    {
        this.Name = name;
        this.MainWindow = wind;
        Tasking.tasks.Add(this);
    }
    public void Kill()
    {
        Tasking.tasks.Remove(this);
        lunwm.appsopen--;
    }
    public void Enable()
    {
        this.Open = true;
            lunwm.appsopen++;
    }
    public void Disable()
    {
        this.Open = false;
        lunwm.appsopen--;
    }
    public void Execute()
    {
        if(this.Open)
        {
            MainWindow?.Invoke();
        }
    }
}
