//Dev of lnxos 1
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
using Cosmos.Network.Http;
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
using Cosmos.Kernel.Drivers.Usb.Storage;
using Cosmos.Kernel.HAL.DriverKit.Buses.Usb;
using Cosmos.Kernel.System.Audio;
using lnkrnl.win.gui;
using PikExt;
using PikExt.code;
using lnkrnl.win;
using lnkrnl.lua;
using lnkrnl.apps;
namespace lnkrnl.win.gui;
public class LSC
{
    private Canvas _c = Guinvas.canvas;
    private lunwm Window {get;set;}
    private List<(string Text, Color Color)> Buffer = new();
    public LSC(string name, lunwm wind)
    {
        //this.WriteLine($"LSC subsystem: {name}", Color.Green);
        this.Window = wind;
    }
    public void WriteLine(string text, Color textcolor)
    {
        Buffer.Add((text, textcolor));
    }
    public void Clear()
    {
        Buffer.Clear();
    }
    public void DrawBuffer()
    {
        int x = Window.winSetts.x + 10;
        int y = Window.winSetts.y + 30;
        foreach(var line in Buffer)
        {
            _c.DrawString(line.Text, Desktop.fnt,line.Color,x, y);
            y += 20;
        }
    }
}