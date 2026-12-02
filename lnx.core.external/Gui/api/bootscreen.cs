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

public class bootscreen
{
    public static void launch(string text, uint time, Canvas bootscreen)
    {
        bootscreen.Clear(Color.FromArgb(0,0,0));
        bootscreen.DrawImage(Desktop.icon, 837, 187,245,245);
        bootscreen.DrawString(text, Desktop.fnt, Color.FromArgb(255,255,255),866, 982);
        bootscreen.DrawImage(Desktop.applogo, 160, 700,110,110);
        bootscreen.DrawString("LOADED LNRKNL.ELF", Desktop.fnt, Color.FromArgb(255,255,255),143, 844);
        bootscreen.DrawImage(Desktop.info, 900, 700,120,120);
        bootscreen.DrawString("LOADED USER PROFILE", Desktop.fnt, Color.FromArgb(255,255,255),870, 844);
        bootscreen.DrawString("LOADING DESKTOP ", Desktop.fnt, Color.FromArgb(255,255,255),1644, 835);
        bootscreen.DrawImage(Desktop.compImg, 1650, 672,148,148);
        bootscreen.Display();
        Thread.Sleep((int)time);
        
    }
}
