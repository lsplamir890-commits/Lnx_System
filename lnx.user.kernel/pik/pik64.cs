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
using PikExt.code;
namespace PikExt
{
    public class Pik64
    {
        public string path {get;set;}
        public bool byteType {get;set;}
        public Pik64(string tpath)
        {
            if(!File.Exists(tpath))
            {
                throw new Exception($"Pik:Exect:{tpath} This file doesnt exist");
            }
            this.path = tpath;

        }
        public int exec()
        {
            byte[] file = File.ReadAllBytes(path);
            foreach(byte bit in file)
            {
                if(bit.Equals(nonArgs.nooperation))
                {
                    continue;
                }
                else if(bit.Equals(nonArgs.haltHost))
                {
                    while(true)
                        Power.Halt();
                }
                else if(bit.Equals(nonArgs.die))
                {
                    return 1;
                }
                else if(bit.Equals(nonArgs.preExit))
                {
                    return 0;
                }
                stdlib.PrintChk(file);
            }

            return 0;
        }
        // public Pik64(byte[] path)
        // {
            
        // }
    }
}