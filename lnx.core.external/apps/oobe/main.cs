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
namespace lnkrnl;

public class Oobe1
{
    //Extended oobe
    public static Canvas oobe = Canvas.GetFullScreen(InterfaceDevice.target_display_ress);
    public static MultiTasker oobeTask = new(Start);
    public static Window WinData = new Window(770, 532, "OOBE",oobeTask);
    public static lunwm window = new lunwm(WinData);
    public static bool obee = true;
    public static InputBox name = new InputBox(Guinvas.canvas);
    public static InputBox pass = new InputBox(Guinvas.canvas);
    public static Button cnt = new Button(Guinvas.canvas);
    public static Button cancel = new Button(Guinvas.canvas);
    public static void Start()
    {
            // Mode target_display_ress = new Mode(1920, 1080, ColorDepth.ColorDepth32);
            // Canvas.GetFullScreen(target_display_ress);
            Log.WriteString("[ LNXOS ] Part 1");
                window.draw(WinData); Log.WriteString("[ LNXOS ] Part 2");

                //oobe.DrawFilledRectangle(Color.FromArgb(255, 217, 217, 217), WinData.x + 0, WinData.y + 0, 770, 20);
                oobe.DrawFilledRectangle(Color.FromArgb(255, 161, 161, 161), WinData.x + 0, WinData.y + 20, 770, 512);
                oobe.DrawString("LNX OS SETUP PROGRAM", Desktop.fnt, Color.FromArgb(0, 0, 0), WinData.x + 10, WinData.y + 40);
                oobe.DrawFilledRectangle(Color.FromArgb(255, 217, 217, 217), WinData.x + 53, WinData.y + 81, 663, 370);
                oobe.DrawString("The oobe will ask you a few questions then you can use LNXOS!", Desktop.fnt, Color.FromArgb(0, 0, 0), WinData.x + 67, WinData.y + 95);
                oobe.DrawString("Type your username you want to use here:", Desktop.fnt, Color.FromArgb(0, 0, 0), WinData.x + 67, WinData.y + 145);
                oobe.DrawString("Type the password you would want Here (Or leave it empty):", Desktop.fnt, Color.FromArgb(0, 0, 0), WinData.x + 67, WinData.y + 221);

                name.Draw(WinData.x + 67, WinData.y + 165, 143, 16);
                pass.Draw(WinData.x + 67, WinData.y + 241, 143, 16, true);
                Log.WriteString("[ LNXOS ] Part 3");
                cancel.Draw("Cancel (shutdown)", WinData.x + 31, WinData.y + 491, 113, 27, Color.FromArgb(255, 192, 56, 56), () => { Power.Shutdown(); });

                cnt.Draw("Continue", WinData.x + 629, WinData.y + 491, 103, 27, Color.FromArgb(255, 79, 192, 56), () =>
                {
                    if(pass.text == "")
                    {
                        pass.text = "User";
                    }
                    
                    bootscreen.launch("Setup is updating your data", 5600,oobe);
                    obee = false;
                    Directory.CreateDirectory($"/mnt/Users/{name.text}");
                    Directory.CreateDirectory($"/mnt/Users/{name.text}/Desktop");
                    Directory.CreateDirectory($"/mnt/Users/{name.text}/Documents");
                    Directory.CreateDirectory($"/mnt/Users/{name.text}/Downloads");
                    Directory.CreateDirectory($"/mnt/Users/{name.text}/projects");
                    
                    File.WriteAllText("/mnt/LNXsys/System64/LunDos.ini", $"username={name.text}\n");
                    File.AppendAllText("/mnt/LNXsys/System64/LunDos.ini", $"password={pass.text}\n");
                    File.AppendAllText("/mnt/LNXsys/System64/LunDos.ini", $"fontPath=/mnt/LNXsys/Fonts/mainfont.ttf\n");
                    File.AppendAllText("/mnt/LNXsys/System64/LunDos.ini", $"GuiOnBoot=true\n");
                    //File.AppendText();
                    File.Delete("/mnt/lnxsys/system64/instluviz.lze");
                    Console.Clear();
                    txtMgr.warn("LNXOS has setup your computer. Press any key to reboot...");
                    Console.ReadKey();
                    Power.Reboot();
                });

            




    }
}
