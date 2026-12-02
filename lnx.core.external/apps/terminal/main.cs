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
using lnkrnl.exe;
namespace lnkrnl;

public class Terminal
{
    public static Canvas terminal = Canvas.GetFullScreen(InterfaceDevice.target_display_ress);
    public static MultiTasker terminalTask = new(Start);
    public static Window WinData = new Window(742, 472, "LSC WRAPER",terminalTask);
    public static lunwm window = new lunwm(WinData);
    public static LSC conhost = new("Terminal", window);
    public static InputBox input = new(terminal);
    public static void Start()
    {
            window.draw(WinData); 
            terminal.DrawFilledRectangle(Color.FromArgb(255,0,0,0),WinData.x + 0, WinData.y + 20, 742, 449);
            terminal.DrawString($"{mainKrn.username}@:~{Directory.GetCurrentDirectory()} $", Desktop.fnt, Color.FromArgb(0,255,55),WinData.x + 0, WinData.y + 425);
            input.Draw(WinData.x + 0, WinData.y + 454, 742, 15);
            
            
            new Button(terminal).Draw("Send to conhost",WinData.x + 617, WinData.y + 422, 94, 15,Color.FromArgb(255,166,227,161), () => {Terminal.Parser(conhost);});
            conhost.DrawBuffer();




    }
    public static bool branding = true;
    public static void Parser(LSC conhost)
    {
        conhost.Clear();
        if(branding) conhost.WriteLine("Basic terminal made by jsplashh", Color.Green);
        if(input.text.StartsWith("echo"))
        {
            try
            {
                string text = input.text.Substring(5);
                conhost.WriteLine(text, Color.White);
            }
            catch (Exception e)
            {
                conhost.WriteLine($"[ ERR ] {e.Message}", Color.Red);
            }
        }
        else if(input.text.StartsWith("start"))
        {
            try
            {
                string path = input.text.Substring(6);
                ln_exe_launcher executable = new(path);
                executable.GetSections(conhost);
                executable.execute(conhost);
            }
            catch (Exception e)
            {
                conhost.WriteLine($"[ ERR ] {e.Message}", Color.Red);
            }
        }
        else if(input.text.StartsWith("cd"))
        {
            try
            {
                string dir = input.text.Substring(3);
                Directory.SetCurrentDirectory(dir);
            }
            catch (Exception e)
            {
                conhost.WriteLine($"[ ERR ] {e.Message}", Color.Red);
            }
        }
        else if(input.text.StartsWith("stop"))
        {
            try
            {
                string text = input.text.Substring(5);
                if(text.Contains("-gui"))
                {
                    Console.Clear();
                    mainKrn.CliShell();
                }
                else if(text.Contains("-currconhost"))
                {
                    terminalTask.Disable();
                }
                else
                {
                    conhost.WriteLine("Incorrect parameter, Give parameter -currconhost or -gui", Color.Red);
                }
            }
            catch (Exception e)
            {
                conhost.WriteLine($"[ ERR ] {e.Message}", Color.Red);
            }
        }
        // else if(input.text.StartsWith("type"))
        // {
        //     try
        //     {
        //         string dir = input.text.Substring(5);
        //         conhost.WriteLine("");
        //     }
        //     catch (Exception e)
        //     {
        //         conhost.WriteLine($"[ ERR ] {e.Message}", Color.Red);
        //     }
        // }

        else if(input.text.Contains("$echo"))
        {
            try
            {
                branding = false;
            } catch(Exception e)
            {
                conhost.WriteLine($"[ ERR ] {e.Message}", Color.Red);
            }
            
        }

        //No arguments commands
        else if(input.text.Contains("dir"))
        {
            try
            {
                string[] files = Directory.GetFiles(Directory.GetCurrentDirectory());
                string[] dirs = Directory.GetDirectories(Directory.GetCurrentDirectory());
                conhost.WriteLine($"Files/folders in Current directory are:", Color.White);
                
                foreach(string file in files)
                {
                    string filez = file.Split(Directory.GetCurrentDirectory() + "/")[1];
                    if(filez.StartsWith('$'))
                    {
                        continue;
                    }
                    conhost.WriteLine($"[ File ] {filez}",Color.White);
                }
                foreach(string dir in dirs)
                {
                    string dirc = dir.Split(Directory.GetCurrentDirectory() + "/")[1];
                    if(dirc.StartsWith('$'))
                    {
                        continue;
                    }
                    conhost.WriteLine($"[ DIR ] {dirc}",Color.White);
                }
            }
            catch (Exception e)
            {
                conhost.WriteLine($"[ ERR ] {e.Message}", Color.Red);
            }
        }
        else
        {
            conhost.WriteLine($"[ ERR ] Unknown command '{input.text}'", Color.Red);
        }
        
    }
}