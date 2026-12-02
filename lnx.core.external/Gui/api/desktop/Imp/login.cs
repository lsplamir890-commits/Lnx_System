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

public class LogIn
{
    public static InputBox pass = new InputBox(Guinvas.canvas);
    public static void launch(Canvas login)
    {
        bool open = true;
        while(open)
        {
            login.Clear(Color.FromArgb(0,0,0));
            login.DrawImage(Desktop.deskImg, 0, 0);
            login.DrawImage(Desktop.warn , 0, 1030,50,50);
            login.DrawImage(Desktop.pfp, 860, 367,141,142);
            login.DrawString($"{mainKrn.username}", Desktop.fnt, Color.FromArgb(255,255,255),897, 545);
            login.DrawImage(Desktop.usersImg, 25, 14,94,94);
            login.DrawString("DESKTOP ENVORIMENT",Desktop.fnt, Color.FromArgb(255,255,255),119, 61);
            pass.Draw(860, 585, 149, 34,true);
            new Button(login).Draw("LOG IN",876, 655, 117, 38,Color.FromArgb(255,88,167,64), () =>
            {
                if(pass.text == UtilityLNX.ReadIni("/mnt/LNXsys/System64/LunDos.ini", "password"))

                    open = false;
            });
            login.DrawImage(Desktop.cursor,MouseManager.X,MouseManager.Y); // cursor
            login.Display();
        }
        
    }
}
