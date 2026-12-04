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
public abstract class BaseCmd
{
    public abstract string name {get;}
    public abstract string desc {get;}
    public abstract void exec(string args);
}
public class Command
{
    public static string[] Args = Array.Empty<string>();
    public static Dictionary<string, Func<string>> commands = new Dictionary<string, Func<string>>();
    public static void Add(string cmdname, Func<string> action)
    {
        if (!commands.TryAdd(cmdname, action))
        {
            txtMgr.error($"Shell Error. Failed to add a command, You cant use this command or it does exist:{cmdname}");
        }
        txtMgr.aprove($"Succesfully registered Command name: {cmdname}");
    }
    public static void UnAdd(string cmdname)
    {
        if (!commands.Remove(cmdname))
        {
            txtMgr.error("unknown error");
        }
    }
}