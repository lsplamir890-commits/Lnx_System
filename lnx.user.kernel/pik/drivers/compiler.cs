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
namespace PikExt.code;
public class Gener
{
    public static void open(string path,string otpath)
    {
        
        if(!File.Exists(path))
        {
            throw new Exception("Not valid file path");
        }
        File.AppendAllBytes(otpath,stdlib.StartHeader);
        string[] file = File.ReadAllLines(path);
        int lines = 0;
        foreach(string line in file)
        {
            lines ++;
            if(line.StartsWith("nop"))
            {
                File.AppendAllBytes(otpath,new byte[] {(byte)nonArgs.nooperation});
            }
            else if(line.StartsWith("ext"))
            {
                File.AppendAllBytes(otpath,new byte[] {(byte)nonArgs.preExit});
            }
            else if(line.StartsWith("stop()"))
            {
                File.AppendAllBytes(otpath,new byte[] {(byte)nonArgs.die});
            }
            else if(line.StartsWith("hlt"))
            {
                File.AppendAllBytes(otpath,new byte[] {(byte)nonArgs.haltHost});
            }
            else if(line.StartsWith("bff="))
            {
                File.AppendAllBytes(otpath,types.Chars(line));
            }
            else
            {
                throw new Exception($"PIKA:{lines} what do you mean by {line}");
            }
        }
        
    }
}