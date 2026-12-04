using System;
using Sys = Cosmos.Kernel.System;
using System.IO;
using Cosmos.Kernel.System.Storage;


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
namespace lnkrnl.lua;
public class Lua
{
    public static void Run(string Path, string arguments)
    {
        try
        {
            taskMgr.init("Lua");
            LuaInterpreter lua = new()
            {
                WorkingDirectory = $"{Directory.GetCurrentDirectory()}"  
            };
            LuaLibs.ActualInt(lua);
            lua.DoFile($"{Path}",arguments);
            taskMgr.end("Lua");
            return;
        }
        catch(LuaException e)
        {
            Console.WriteLine($"{e.Message}");
            Console.WriteLine(e.LuaStackTrace);
        }
        taskMgr.end("Lua");
    }   
    public static void Environment()
    {
        try
        {
            taskMgr.init("Lua");
            LuaInterpreter lua = new()
            {
                WorkingDirectory = $"{Directory.GetCurrentDirectory()}"  
            };
            
            LuaLibs.ActualInt(lua);
            Console.Clear();
            txtMgr.info($"lua 5.2.0 interpreter\nWorking directory:{Directory.GetCurrentDirectory()}");
            lua.RunPrompt();
            taskMgr.end("Lua");
            return;
        }
        catch(LuaException e)
        {
            Console.WriteLine($"{e.Message}");
            Console.WriteLine(e.LuaStackTrace);
        }
        taskMgr.end("Lua");
    }   
}