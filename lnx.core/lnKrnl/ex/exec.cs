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
using lnkrnl.userland;
using System.Text;
using lnkrnl.exe.table;
namespace lnkrnl.exe;
public class ln_exe_launcher
{
    public string path {get;set;}
    public ln_exe_launcher(byte[] bytes)
    {
        this.path = "/mnt/$TEMP/d%kAds.exe";
        File.WriteAllBytes(this.path, bytes);
        return;
    }
    public ln_exe_launcher(string path)
    {
        this.path = path;
    }
    public void ForceClose(string Reason)
    {
        txtMgr.warn("EXECUTABLE lnxoscall decided to close as because of this reason:");
        txtMgr.error(Reason);   
        lnxoscalls.end("EXECUTABLE");
    }
    public void GetSections()
    {
        try
        {
            List<string> sections = new List<string>();
            foreach(byte bit in File.ReadAllBytes(path))
            {
                if(bit == (byte)sects.text)
                {
                    sections.Add(".text");
                }
                else if(bit == (byte)sects.rdata)
                {
                    sections.Add(".rdata");
                }
                else if(bit == (byte)sects.deb)
                {
                    sections.Add(".debug");
                }
            }
            string[] result = sections.ToArray();
            foreach(string head in result)
            {
                txtMgr.info($"Found an {head} section");
            }
        }
        catch
        {
            txtMgr.error($"Failed to list every section of executable: {path}");
        }
    }
    public void GetSections(LSC conhost)
    {
        try
        {
            List<string> sections = new List<string>();
            foreach(byte bit in File.ReadAllBytes(path))
            {
                if(bit == (byte)sects.text)
                {
                    sections.Add(".text");
                }
                else if(bit == (byte)sects.rdata)
                {
                    sections.Add(".rdata");
                }
                else if(bit == (byte)sects.deb)
                {
                    sections.Add(".debug");
                }
            }
            string[] result = sections.ToArray();
            foreach(string head in result)
            {
                conhost.WriteLine($"Found an {head} section", Color.Blue);
            }
        }
        catch
        {
            conhost.WriteLine($"Failed shownig a header", Color.Red);
        }
    }
    public int execute(LSC txtMgr)
    {
        try
        {
            bool runningAsKern = false; // True = Kernel mode (e.g. A driver), False = User mode (e.g. A normal program)
            bool charIsOpen = false;
            string currSect = ".data";
            string usrchar = "";
            byte[] file = File.ReadAllBytes(path);

            if (file[0] != (byte)'M' || file[1] != (byte)'Z')
                throw new Exception("Not valid executable file");
            lnxoscalls.Call(3,"EXECUTABLE");
            foreach(byte bit in file)
            {
                if(charIsOpen)
                {
                    if((char)bit == '|')
                    {
                        charIsOpen = false;
                        txtMgr.WriteLine(usrchar,Color.White);
                        usrchar = "";
                        continue; 
                    }
                    usrchar += (char)bit;
                    charIsOpen = false;
                    continue;
                }
                else if(bit == (byte)table.appRunMode.krn)
                {
                    runningAsKern = true;
                }
                else if(bit == (byte)table.appRunMode.usr)
                {
                    runningAsKern = false;
                }
            
                        // if (file[0] != (byte)'M' || file[1] != (byte)'Z')
                        // {
                        //     continue;   
                        // }
                else if(bit == (byte)table.sects.text)
                {
                    currSect = ".text";
                }
                else if(bit == (byte)table.sects.rdata)
                {
                    currSect = ".rdata";
                }
                else if(bit == (byte)table.sects.deb)
                {
                    currSect = ".debug";
                }
                else if(bit == (byte)table.instruccionSet.hlt)
                {
                    if(!runningAsKern)
                    {
                        txtMgr.WriteLine("The program your running has tried to run a halt instruccion. it was stopped since it isnt a driver.", Color.Red);
                        return 1;
                    }

                    while(true)
                        Power.Halt();
                }
                else if(bit == (byte)table.instruccionSet.rbt)
                {
                    if(!runningAsKern)
                    {
                        txtMgr.WriteLine("The program your running has tried to run a reboot instruccion. it was stopped since it isnt a driver.", Color.Red);
                        return 1;
                    }
                    
                    Power.Reboot();
                }
                else if(bit == (byte)table.instruccionSet.sht)
                {
                    if(!runningAsKern)
                    {
                        txtMgr.WriteLine("The program your running has tried to run a shutdown instruccion. it was stopped since it isnt a driver.", Color.Red);
                        return 1;
                    }
                    
                    Power.Shutdown();
                }
                else if(bit == (byte)table.instruccionSet.frcq)
                {
                    lnxoscalls.end("EXECUTABLE");
                }
                // else if(bit == (byte)table.instruccionSet.rdk)
                // {
                //     usrchar = Console.ReadKey(true).KeyChar.ToString();
                // }
                // else if(bit == (byte)table.instruccionSet.cmp)
                // {
                //     usrchar = Console.ReadKey(true).KeyChar.ToString();
                //     //if(usrchar == )
                // }
                else if(bit == (byte)table.instruccionSet.nop)
                {
                    continue;
                }
                else if(bit == (byte)table.instruccionSet.txt)
                {
                    charIsOpen = true;
                }
            }
            //txtMgr.WriteLine("The program your running has tried to run a shutdown instruccion. it was stopped since it isnt a driver.", Color.Red);
            lnxoscalls.end("EXECUTABLE");
                    
            return 0;
        }
        catch(Exception ex)
        {
            lnxoscalls.end("EXECUTABLE");
            txtMgr.WriteLine($"[EXE] {ex.Message}", Color.Red);
            return 1;
        }

    }
    public int execute()
    {
        try
        {
            bool runningAsKern = false; // True = Kernel mode (e.g. A driver), False = User mode (e.g. A normal program)
            bool charIsOpen = false;
            string currSect = ".data";
            string usrchar = "";
            byte[] file = File.ReadAllBytes(path);

            if (file[0] != (byte)'M' || file[1] != (byte)'Z')
                throw new Exception("Not valid executable file");
            lnxoscalls.Call(3,"EXECUTABLE");
            foreach(byte bit in file)
            {
                if(charIsOpen)
                {
                    Console.Write((char)bit);
                    charIsOpen = false;
                    continue;
                }
                else if(bit == (byte)table.appRunMode.krn)
                {
                    runningAsKern = true;
                }
                else if(bit == (byte)table.appRunMode.usr)
                {
                    runningAsKern = false;
                }
            
                        // if (file[0] != (byte)'M' || file[1] != (byte)'Z')
                        // {
                        //     continue;   
                        // }
                else if(bit == (byte)table.sects.text)
                {
                    currSect = ".text";
                }
                else if(bit == (byte)table.sects.rdata)
                {
                    currSect = ".rdata";
                }
                else if(bit == (byte)table.sects.deb)
                {
                    currSect = ".debug";
                }
                else if(bit == (byte)table.instruccionSet.hlt)
                {
                    if(!runningAsKern)
                    {
                        ForceClose("A executable tried to run a Halt function as user mode. For your safety it closed");
                        return 1;
                    }

                    while(true)
                        Power.Halt();
                }
                else if(bit == (byte)table.instruccionSet.rbt)
                {
                    if(!runningAsKern)
                    {
                        ForceClose("A executable tried to run a Reboot function as user mode. For your safety it closed");
                        return 1;
                    }
                    
                    Power.Reboot();
                }
                else if(bit == (byte)table.instruccionSet.sht)
                {
                    if(!runningAsKern)
                    {
                        ForceClose("A executable tried to run a Shutdown function as user mode. For your safety it closed");
                        return 1;
                    }
                    
                    Power.Shutdown();
                }
                else if(bit == (byte)table.instruccionSet.frcq)
                {
                    lnxoscalls.end("EXECUTABLE");
                }
                // else if(bit == (byte)table.instruccionSet.rdk)
                // {
                //     usrchar = Console.ReadKey(true).KeyChar.ToString();
                // }
                else if(bit == (byte)table.instruccionSet.cmp)
                {
                    usrchar = Console.ReadKey(true).KeyChar.ToString();
                    //if(usrchar == )
                }
                else if(bit == (byte)table.instruccionSet.nop)
                {
                    continue;
                }
                else if(bit == (byte)table.instruccionSet.txt)
                {
                    charIsOpen = true;
                }
            }
            Console.WriteLine("\n[ EXE ] Exited userland call (lnx-os-execute call)");
            lnxoscalls.end("EXECUTABLE");
                    
            return 0;
        }
        catch(Exception ex)
        {
            lnxoscalls.end("EXECUTABLE");
            txtMgr.error($"[EXE] {ex.Message}");
            return 1;
        }

    }
}