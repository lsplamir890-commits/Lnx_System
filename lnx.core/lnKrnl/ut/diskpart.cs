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
public class diskpart
{
    public static bool DiskPartIsOpen = true;
    public static void Launch()
    {
        Console.Clear();
        txtMgr.aprove("initialized diskpart for C#");

        while(true)
        {
            txtMgr.custom(ConsoleColor.White,"DISKPART> ");
            string? inpt = Console.ReadLine().ToLower().Trim();
            if(inpt.StartsWith("mnt"))
            {
                
                try
                {
                    string partid = inpt.Split(" ")[1];
                    string MntPath = inpt.Split(" ")[2];
                    if(!VfsManager.TryMount("fat",StorageManager.Partitions[int.Parse(partid)],MountFlags.None,MntPath,out VfsMount? outmnt))
                    {
                        txtMgr.error($"DISKPART:{partid}:{MntPath} Failed to mount..");
                    }
                }
                catch
                {
                    txtMgr.error("usage: mnt <partition> <mnt_path>");
                }
            }
            else if(inpt.StartsWith("unmnt"))
            {
                
                try
                {
                    string MntPath = inpt.Split(" ")[1];
                    if(!VfsManager.TryUnmount(MntPath))
                    {
                        txtMgr.error($"DISKPART:{MntPath} Failed to unmount..");
                    }
                }
                catch
                {
                    txtMgr.error("usage: unmnt <mnt_path>");
                }
            }
            else if(inpt == "exit")
            {
                return;
            }
            else
            {
                txtMgr.error("unknown command");
            }
        }
    }
}