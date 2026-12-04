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
using System.Text;
using lnkrnl.exe.table;
namespace lnkrnl.exe;
public class Nasm
{
    public static void Compile(string path, string outpath)
    {
        using FileStream fs = new FileStream(outpath, FileMode.Create, FileAccess.Write);
        using BinaryWriter Dest = new BinaryWriter(fs);
        Dest.Write(Encoding.ASCII.GetBytes("MZ"));
        //string[] file = File.ReadAllLines(path);
        foreach(string bline in File.ReadLines(path))
        {

            string line = bline.TrimStart();
            if(line.StartsWith("mv"))
            {
                string text = line.Substring(3);
                //File.AppendAllBytes(outpath, [(byte)instruccionSet.txt, .. Encoding.ASCII.GetBytes(text)]);
                Dest.Write([(byte)instruccionSet.txt, .. Encoding.ASCII.GetBytes(text)]);
            }
            else if(line.StartsWith("nop"))
            {
                Dest.Write([(byte)instruccionSet.nop]);
                //File.AppendAllBytes(outpath,[(byte)instruccionSet.nop]);
            }
            else if(line.StartsWith("hlt"))
            {
                //File.AppendAllBytes(outpath,[(byte)instruccionSet.hlt]);
                Dest.Write([(byte)instruccionSet.hlt]);
            }
            else if(line.StartsWith("$header-after-exec-text"))
            {
                Dest.Write([(byte)sects.text]);
            }
            else if(line.StartsWith("$header-after-exec-debug"))
            {
                Dest.Write([(byte)sects.deb]);
            }
            else if(line.StartsWith("$header-after-exec-rdata"))
            {
                Dest.Write([(byte)sects.rdata]);
            }
            else if(line.StartsWith("service_kernel_0x7c00"))
            {
                //File.AppendAllBytes(outpath,[(byte)appRunMode.krn]); 
                Dest.Write([(byte)appRunMode.krn]);  
            }
            else if(line.StartsWith("user_kernel"))
            {
                //File.AppendAllBytes(outpath,[(byte)appRunMode.usr]);   
                Dest.Write([(byte)appRunMode.usr]);
            }
            else if(line.StartsWith("hlt-r-f"))
            {
                Dest.Write([(byte)instruccionSet.rbt]);
            }
            else if(line.StartsWith("hlt-s-f"))
            {
                Dest.Write([(byte)instruccionSet.sht]);
            }
            else if( line.StartsWith("mmv"))
            {
                string text = line.Substring(4);
                foreach(char c in text)
                {
                    Dest.Write([(byte)instruccionSet.txt, .. Encoding.ASCII.GetBytes($"{c}")]);
                    //File.AppendAllBytes(outpath, [(byte)instruccionSet.txt, .. Encoding.ASCII.GetBytes($"{c}")]);
                }
            }
        }
    }
}