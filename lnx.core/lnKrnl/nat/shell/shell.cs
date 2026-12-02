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
namespace lnkrnl.shell;

public class NewShell
{
    public static bool shell = true;
    public static void BeforeRun()
    {
        txtMgr.info("Registering all commands!");
        txtMgr.warn("This may affect some perfomance");
        Command.Add(HelpCmd.GetName(), HelpCmd.Execute);
        Command.Add(execluaCmd.GetName(), execluaCmd.Execute);
        Command.Add(dirCmd.GetName(), dirCmd.Execute);
        Command.Add(ExitCmd.GetName(), ExitCmd.Execute);
        Command.Add(lsCmd.GetName(), lsCmd.Execute);
        Command.Add(cdCmd.GetName(), cdCmd.Execute);
        Command.Add(nsmCmd.GetName(), nsmCmd.Execute);
        Command.Add(execCmd.GetName(), execCmd.Execute);
        Run();
    }
    public static void Run()
    {
        while (shell)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write($"{mainKrn.username}");
            Console.Write($"@:~{Directory.GetCurrentDirectory()} $ ");
            string input = AskKeyboardForText();
            if (string.IsNullOrEmpty(input))
                continue;

            string[] parts = input.Split(' ');
            string commandName = parts[0];
            if (Command.commands.ContainsKey(commandName))
            {
                Command.Args = parts;
                Command.commands[commandName]();
                Command.Args = Array.Empty<string>();
            }
            else
            {
                txtMgr.error("Unknown command");
            }
        }
        txtMgr.warn("exited from this command model");

    }
    public static string AskKeyboardForText()
    {
        Console.ForegroundColor = ConsoleColor.White;
        string? input = Console.ReadLine().ToLower();
        return input;

    }
}