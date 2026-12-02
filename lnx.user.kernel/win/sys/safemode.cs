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
public class SafeKrn
{
    static public void launch()
    {
        
        txtMgr.aprove("SAFE MODE LAUNCHED SUCCESFULLY");
        txtMgr.warn("STARTING UP VFS.");
        CliShell();
    } 
    static public void CliShell()
    {
        while(true)
        {
            txtMgr.custom(ConsoleColor.Magenta, $"SAFEMODE@:{Directory.GetCurrentDirectory()} $ ");
            
            string? input = Console.ReadLine().ToLower();
            if (string.IsNullOrEmpty(input))
                continue;
            if (input.StartsWith("mkdir -p "))
            {
                string directory = input.Substring("mkdir -p ".Length).Trim();
                try
                {
                    Directory.CreateDirectory(directory);
                    Console.WriteLine($"Directory '{directory}' created successfully.");
                }
                catch (Exception e)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Failed to create directory '{directory}'");
                }
                continue;
            }
            else if (input.StartsWith("cd "))
            {
                string directory = input.Split(" ")[1].Trim();
                try
                {

                    Directory.SetCurrentDirectory($"{Directory.GetCurrentDirectory()}/{directory}");

                }
                catch
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"{directory} is missing or its corrupt and damaged");
                }
                continue;
            }
            switch(input)
            {
                case "ls":
                    UtilityLNX.listfolder();
                break;
                case "help":
                    txtMgr.normal("Available commands:");
                    txtMgr.normal("  Help       - Shows this text ");
                    txtMgr.normal("  Clear      - Clears the screen ");
                    txtMgr.normal("  Halt       - Halts the computer");
                    txtMgr.normal("  Crash      - Force's a crash");
                    txtMgr.normal("  Tasks      - Shows every process running");
                    txtMgr.normal("  Lua        - Launches a lua envoriment");
                    txtMgr.normal("  Format     - Starts formmating the main partition as fat32");
                    txtMgr.normal("  cd         - changes directory");
                    txtMgr.normal("  ls         - Lists files and folders on the current directory");

                break;
                case "clear":
                    Console.Clear();      
                break;
                case "halt":
                    UtilityLNX.halt();
                break;
                case "crash":
                    UtilityLNX.SafePanic("CRASH_ON_PURPOSE", "0x00000");
                break;
                case "tasks":
                    taskMgr.List();
                break;
                case "lua":
                    Lua.Environment();
                break;
                default:
                    txtMgr.error($"\"{input}\" is not a command");
                break;
            }
        } 
        
    }
}