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
namespace lnkrnl.userland;
public class lnxoscalls
{
    private static bool callRunning = false;
    private static Dictionary<string,int> calls = new Dictionary<string, int>();
    public static string Call(int lvl, string name)
    {
        if(lvl == 1)
        {
            if(!callRunning)
            {
                callRunning = true;
                Log.Write($"A level 1 system call was called and set to adress 0xABCD{lvl}");
                calls.Add(name,lvl);
                return name;
            }
            return name;
        }
        else if(lvl == 2)
        {   
            if(!callRunning)
            {
                callRunning = true;
                Log.Write($"A level 2 system call was called and set to adress 0xABCD{lvl}");
                calls.Add(name,lvl);
                return name;
            }
            return name;
        }
        else if(lvl == 3)
        {
            if(!callRunning)
            {
                callRunning = true;
                Log.Write($"A level 3 system call was called and set to adress 0xABCD{lvl}");
                txtMgr.warn("A level 3 system call will be ran!");
                calls.Add(name,lvl);
                return name;
            }
            return name;
        }
        else
        {
            txtMgr.error($"Invalid level while making call {name} (Specified level is {lvl})");
            return "invalid call level";

        }
    }
    public static void end(string name)
    {
        try
        {
            callRunning = false;
            calls.Remove(name);
        }
        catch
        {
            txtMgr.error($"error while ending call {name} while it will still mark callRunning to false, You should take that to count");
        }

        
    }
}