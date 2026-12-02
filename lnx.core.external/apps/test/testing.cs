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
public class Testing
{
    public static Canvas test = Guinvas.canvas;
    public static MultiTasker task = new(Start);
    public static Window testWin1Data = new Window(1000,700,"Test window",task, 1920 / 2, 1080 / 2);
    public static lunwm window = new lunwm(testWin1Data);
    public static InputBox box = new InputBox(test);
    public static void Start()
    {
            
            window.draw(testWin1Data);
            test.DrawString("hello this is an normal form!", Desktop.fnt, Color.FromArgb(0,0,0),testWin1Data.x + 238, testWin1Data.y + 52);
            test.DrawFilledRectangle(Color.FromArgb(255,26,86,238),testWin1Data.x + 73, testWin1Data.y + 70, 60, 262);
            test.DrawFilledRectangle(Color.FromArgb(255,217,217,217),testWin1Data.x + 234, testWin1Data.y + 98, 186, 38);
            test.DrawFilledRectangle(Color.FromArgb(255,243,0,0),testWin1Data.x + 181, testWin1Data.y + 176, 100, 100);
            test.DrawFilledRectangle(Color.FromArgb(255,57,243,0),testWin1Data.x + 344, testWin1Data.y + 229, 100, 100);
            test.DrawString("Im going to have some few features you can test!", Desktop.fnt, Color.FromArgb(0,0,0),testWin1Data.x + 31, testWin1Data.y + 352);

            
            box.Draw(testWin1Data.x + 185, testWin1Data.y + 292, 81, 16);
            Button reboot = new Button(test);
            reboot.Draw("test",testWin1Data.x + 399, testWin1Data.y + 179,100,50,Color.Gray, () => {Power.Reboot();});



    }
}