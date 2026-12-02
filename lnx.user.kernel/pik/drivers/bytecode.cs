using System;
using Sys = Cosmos.Kernel.System;
using System.IO;
using Cosmos.Kernel.System.Storage;
using Cosmos.Kernel.System.FileSystem.Fat;
using Cosmos.Kernel.System;
using System.IO;
using Cosmos.Kernel.System.FileSystem;
using Cosmos.Kernel.HAL.Devices.Storage;
using System.IO;
using System.Text;
using System.Runtime.InteropServices;
//this is a byte helper to inidicate each instrccion
namespace PikExt.code;
public enum nonArgs : byte
{
    haltHost = 0x3D,
    preExit = 0x01,
    die = 0x34,
    nooperation = 0x00
}
public enum hostType : byte
{
    x64 = 0x64,
    x86 = 0x86, //can be deleted
    arm = 0x65, //can be deleted
    ibm = 0x20, //can be deleted
    powerPc = 0x01 //can be deleted
}
public  class types
{
    public static byte[] Chars(string line)
    {
        string charStart = line.Split('"')[1];
        string text = charStart.Split('"')[0];
        byte[] oText = [0xBD, .. Encoding.ASCII.GetBytes(text),0xBD];
        return oText;
    }
    public static string Integer(string line)
    {
        string charStart = line.Split('^')[1];
        string text = charStart.Split('^')[0];
        
        return text;
    }
}
public class stdlib
{
    public static byte[] StartHeader = [0xDD,.. Encoding.ASCII.GetBytes("PIK0.3"), 0xDE];
    
    public static void PrintChk(byte[] bytes)
    {
        bool active = false;
        foreach(byte bit in bytes)
        {
            while(active)
            {
                if(bit == 0xBD)
                {
                    return;
                }
                Console.Write(bit.ToString());
            }
            if(bit == 0xBD)
            {
                active = true;
                return;
            }
            
        }
        Console.WriteLine();
    }
}