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
namespace lnkrnl.apps;
public class Settings
{
    public static Canvas settings = Guinvas.canvas;
     public static MultiTasker task = new(Start);
    public static Window data = new Window(679,449,"SETTINGS", task);
    public static lunwm window = new lunwm(data);
    public static void Start()
    {
        window.draw(data);
        settings.DrawFilledRectangle(Color.FromArgb(255,48,52,70),data.x + 0, data.y + 20, 339, 429);
        settings.DrawString("Personalization:",  Desktop.fnt, Color.FromArgb(255,255,255),data.x + 9, data.y + 33);
        settings.DrawFilledRectangle(Color.FromArgb(255,133,193,220),data.x + 17, data.y + 106, 97, 21);
        settings.DrawString("WINDOWS 7",  Desktop.fnt, Color.FromArgb(35,38,52),data.x + 17, data.y + 106);
        settings.DrawFilledRectangle(Color.FromArgb(255,202,158,230),data.x + 155, data.y + 106, 67, 21);
        settings.DrawString("NEBULA",  Desktop.fnt, Color.FromArgb(36,37,43),data.x + 155, data.y + 106);
        settings.DrawString("Advanced:",  Desktop.fnt, Color.FromArgb(255,255,255),data.x + 12, data.y + 259);
        settings.DrawFilledRectangle(Color.FromArgb(255,148,226,213),data.x + 65,data.y +  351, 139, 18);
        settings.DrawString("Enable console on boot", Desktop.fnt, Color.FromArgb(30,30,30),data.x + 65, data.y + 351);
        settings.DrawFilledRectangle(Color.FromArgb(255,171,129,197),data.x + 30, data.y + 304, 69, 18);
        settings.DrawString("Regular font",  Desktop.fnt, Color.FromArgb(30,30,30),data.x + 30, data.y + 304);
        settings.DrawFilledRectangle(Color.FromArgb(255,171,129,197),data.x + 208, data.y + 303, 69, 18);
        settings.DrawString("Comic sans",  Desktop.fnt, Color.FromArgb(30,30,30),data.x + 208, data.y + 303);
        settings.DrawString("Profile settings (may crash the os if changed):",  Desktop.fnt, Color.FromArgb(255,255,255),data.x + 351, data.y + 42);
        settings.DrawFilledRectangle(Color.FromArgb(255,217,217,217),data.x + 371, data.y + 116, 100, 15);
        settings.DrawString("Username:",  Desktop.fnt, Color.FromArgb(255,255,255),data.x + 371, data.y + 101);
        settings.DrawFilledRectangle(Color.FromArgb(255,217,217,217),data.x + 371, data.y + 190, 100, 15);
        settings.DrawString("Password:", Desktop.fnt, Color.FromArgb(255,255,255),data.x + 371, data.y + 175);
        

    }
}