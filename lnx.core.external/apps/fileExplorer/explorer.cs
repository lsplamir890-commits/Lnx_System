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
public class FileExplor
{
    public static Window expl = new Window(596,441,"");
    public static lunwm window = new lunwm(expl);
    public static void Start(Canvas explorer)
    {
        //lunwm.regWin(expl);
        explorer.DrawFilledRectangle(Color.FromArgb(255,54,54,54),expl.x + 0, expl.y + 0, 596, 441);
        explorer.DrawFilledRectangle(Color.FromArgb(255,162,162,162),expl.x + 0,expl.y +  0, 596, 37);
        explorer.DrawString("FILE EXPLORER", Desktop.fnt, Color.FromArgb(255,255,255),expl.x + 14, expl.y + 11);
        explorer.DrawFilledRectangle(Color.FromArgb(255,217,217,217),expl.x + 0, expl.y + 37, 96, 404);

        Button docs = new Button(explorer);
        Button vids = new Button(explorer);
        Button imgs = new Button(explorer);
        Button projs = new Button(explorer);
        Button drv = new Button(explorer);
        Button fil = new Button(explorer);
        Button dir = new Button(explorer);
        docs.Draw("Documents",expl.x + 8, expl.y + 79, 68, 16, Color.FromArgb(255,81,81,81), ()=>{Directory.SetCurrentDirectory($"/mnt/Users/{mainKrn.username}/documents");} );
        vids.Draw("Videos",expl.x + 8, expl.y + 115, 68, 16, Color.FromArgb(255,81,81,81), ()=>{Directory.SetCurrentDirectory($"/mnt/Users/{mainKrn.username}/videos");} );
        imgs.Draw("Images",expl.x + 8, expl.y + 151, 68, 16, Color.FromArgb(255,81,81,81), ()=>{Directory.SetCurrentDirectory($"/mnt/Users/{mainKrn.username}/images");} );
        projs.Draw("Projects",expl.x + 8, expl.y + 187, 68, 16, Color.FromArgb(255,81,81,81), ()=>{Directory.SetCurrentDirectory($"/mnt/Users/{mainKrn.username}/Projects");} );
        drv.Draw("mnt Drive",expl.x + 8, expl.y + 223, 68, 16, Color.FromArgb(255,81,81,81), ()=>{Directory.SetCurrentDirectory($"/mnt");} );
        fil.Draw("File Create",expl.x + 113, expl.y + 52, 63, 17, Color.FromArgb(255,255,255,255), ()=>{File.Create($"{Directory.GetCurrentDirectory()}/Untitled.txt");} );
        dir.Draw("Projects",expl.x + 266, expl.y + 52, 63, 17, Color.FromArgb(255,255,199,45), ()=>{Directory.CreateDirectory($"{Directory.GetCurrentDirectory()}/Untitled");} );
        int y = expl.y + 84;
        foreach(string file in Directory.GetFiles(Directory.GetCurrentDirectory()))
        {
            if(UtilityLNX.IsFile(file))
            {
                explorer.DrawFilledRectangle(Color.FromArgb(255,88,88,88),expl.x + 96, y, 500, 16);
                explorer.DrawString(file.Split(Directory.GetCurrentDirectory() + "/")[1], Desktop.fnt, Color.FromArgb(255,255,255),expl.x +173, y);
                explorer.DrawImage(new Png(EmbeddedResource.ReadBytes("lnkrnl.resources.icn.png")), expl.x + 114, y,11,11);
                return;
            }
            
        
                explorer.DrawFilledRectangle(Color.FromArgb(255,88,88,88),expl.x + 96, y, 500, 16);
                explorer.DrawString(file.Split(Directory.GetCurrentDirectory() + "/")[1], Desktop.fnt, Color.FromArgb(255,255,255),expl.x + 173, y);
                explorer.DrawImage(new Png(EmbeddedResource.ReadBytes("lnkrnl.resources.fld.png")), expl.x + 114, y,11,11);
        
        }




    }
}