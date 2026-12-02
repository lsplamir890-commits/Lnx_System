//Dev of lnxos 1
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
using System.Text;
using lnkrnl.win.gui;
using Cosmos.Native;
using lnkrnl.exe;

namespace lnkrnl;

public class InstallService
{
    public static void rebootPrompt()
    {
        txtMgr.normal("Your computer needs to reboot to continue...");
        txtMgr.normal($"It will automaticly reboot in 5 seconds");
        Thread.Sleep(5000);
        Power.Reboot();

    }
 
    public static void lnfs_data()
    {
        Directory.CreateDirectory("/mnt/$RECYCLE.BIN");
        Directory.CreateDirectory("/mnt/$TEMP");
        Directory.CreateDirectory("/mnt/$fsvoldata");
        File.WriteAllBytes("/mnt/$fsvoldata/state", [0xDF, .. Encoding.ASCII.GetBytes("partition 1 mnt drive isnt dirty")]);
        Directory.CreateDirectory("/mnt/$Permisions");
    }
    public static void ESPINSTALL()
    {

        Directory.CreateDirectory("/efi/EFI/BOOT");
        Directory.CreateDirectory("/efi/KCD/host.wui");

        Directory.CreateDirectory("/efi/BOOT/LIMINE");
        File.WriteAllBytes("/efi/BOOT/LIMINE/limine-bios.sys", EmbeddedResource.ReadBytes("lnkrnl.resources.limine-bios.sys"));
        lnfs_data();
        File.WriteAllBytes("/efi/EFI/BOOT/BOOTX64.EFI", EmbeddedResource.ReadBytes("lnkrnl.resources.BOOTX64.EFI"));
        //File.AppendAllText("/efi/EFI/bcd","[Config]\n;efi_entry=/efi/boot/bootx64.efi");
        //File.AppendAllBytes("/efi/EFI/boot/BOOTX64.CSV", EmbeddedResource.ReadBytes("lnkrnl.resources.bootentry"));
    }
    public static void LimineInstaller()
    {
        int line = 0;
        try
        {

            VfsManager.TryUnmount("/efi"); line++; Console.Write(line);
            VfsManager.TryMount("fat", StorageManager.Partitions[0], MountFlags.None, "/efi", out VfsMount? mountefi);line++; Console.Write(line);
            Directory.CreateDirectory("/efi/EFI/BOOT");
            Directory.CreateDirectory("/efi/KCD/host.wui");
            Directory.CreateDirectory("/efi/BOOT/LIMINE");
            Directory.CreateDirectory("/mnt/lnxsys/system64/host"); line++; Console.Write(line); //DIRECTORY FOR FUTURE USE

            File.WriteAllText("/efi/boot/limine/limine.conf", EmbeddedResource.ReadString("lnkrnl.resources.limine.conf"));line++; Console.Write(line);
            File.WriteAllBytes("/efi/KCD/host.wui/liminepaper.png", EmbeddedResource.ReadBytes("lnkrnl.resources.coolwallpaper.png"));line++; Console.Write(line); // we install it once again cuz limine 
            //doesnt like paths taht arent inside boot or on the main mount
            File.WriteAllBytes("/mnt/LNXsys/System64/host/lnoskrnl.elf", EmbeddedResource.ReadBytes("lnkrnl.resources.kernel.elf"));line++; Console.Write(line);
        }
        catch(Exception e)
        {
            txtMgr.error($"{e.Message} {e}");
            rebootPrompt();
        }
        //RawInstall(EmbeddedResource.ReadBytes("lnkrnl.resources.boot.bin"),0);
        ESPINSTALL();
        // Directory.CreateDirectory("/mnt/boot/limine");

        // Directory.CreateDirectory("/mnt/boot/host.wui");

        //File.AppendAllBytes("/mnt/boot/limine/limine-bios.sys", EmbeddedResource.ReadBytes("lnkrnl.resources.limine-bios.sys"));
    }
    public static void setupChcker()
    {
        try
        {
            if(File.ReadAllText("/mnt/lnxsys/system64/instluviz.lze") == "syst=2")
            {
                part12();
            }
            else if(File.ReadAllText("/mnt/lnxsys/system64/instluviz.lze") == "syst=3gui")
            {
                Guinvas.init(true,true);
                // InterfaceDevice.InitDesktopDriver();
                // Oobe1.Start();
                Power.Reboot();
                //part3();
            }
            else if(File.ReadAllText("/mnt/lnxsys/system64/instluviz.lze") == "syst=3")
            {
                part2();
            }
            else
            {
                return;
            }
        } 
        catch
        {
            return;
        }

    }
    public static void part12()
    {
        UtilityLNX.LegacyFontEnb();
        txtMgr.normal("                         [###############]");
        txtMgr.normal("                          Completing...  ");
        Thread.Sleep(2600);
        txtMgr.info("Compiling Drivers..");
        string[] rebootDrv =
        [
            "mv R",
            "service_kernel_0x7c00",
            "mmv Rebooting...",
            "hlt-r-f"
        ];
        string[] offDrv =
        [
            "mv R",
            "service_kernel_0x7c00",
            "mmv Rebooting...",
            "hlt-r-f"
        ];
        string[] nulldrv =
        [
            "mv R",
            "service_kernel_0x7c00",
            "mmv Shutting down...",
            "hlt-s-f"
        ];
        File.WriteAllLines("/mnt/LNXsys/drivers/null.asm", nulldrv);
        File.WriteAllLines("/mnt/LNXsys/drivers/ss.asm", rebootDrv);
        File.WriteAllLines("/mnt/LNXsys/drivers/sr.asm", offDrv);
        Nasm.Compile("/mnt/LNXsys/drivers/sr.asm","/mnt/LNXsys/drivers/sr.sys");
        Nasm.Compile("/mnt/LNXsys/drivers/ss.asm","/mnt/LNXsys/drivers/ss.sys");
        Nasm.Compile("/mnt/LNXsys/drivers/null.asm","/mnt/LNXsys/drivers/null.sys");
        txtMgr.normal("Would you want to continue in Gui mode? (y/n)");
        ConsoleKeyInfo key = Console.ReadKey(true);
        if(key.Key == ConsoleKey.Y)
        {
            File.WriteAllText("/mnt/lnxsys/system64/lundos.ini", "[default]\nusername=defuser0\npassword=\nfontPath=/mnt/lnxsys/fonts/mainfont.ttf");
            File.WriteAllText("/mnt/lnxsys/system64/instluviz.lze", "syst=3gui");
        }
        else
        {
            File.WriteAllText("/mnt/lnxsys/system64/instluviz.lze", "syst=3");
        }
        
        
        rebootPrompt();
    }
    public static void part1(bool limine = true)
    {

        taskMgr.init("PREINSTALLENV");
        while (true)
        {
            Console.CursorVisible = false;
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.Clear();
        
            // using var reader = new StreamReader(resource);
            // string content = reader.ReadToEnd();
            // Console.WriteLine("Embedded file content: " + content);
            ConsoleKeyInfo key = new ConsoleKeyInfo(' ', ConsoleKey.F2, false, false, false);
            if(limine)
            {
                Console.BackgroundColor = ConsoleColor.Gray;
                txtMgr.normal("=====LNX OS 1 INSTALLER=====");
                Console.BackgroundColor = ConsoleColor.Blue;
                txtMgr.normal("LnxOS Installer will install lnxos on your computer\nit is recommended that your computer is uefi x64.");

                txtMgr.normal($"\n\nYou must press F2 or F3\nLnxOS is open source:\nhttps://github.com/lsplamir890-commits/Lnx_System/\n\nMade by jsplashh 2026 (C)\n\n\n\n\n\n\n\n\n\n\n\n");
                Console.BackgroundColor = ConsoleColor.Gray;

                Console.Write("\nF2 to start setup | Press F3 reformat/format");
                Console.BackgroundColor = ConsoleColor.Blue;
                key = Console.ReadKey(true);
            }
            

            switch (key.Key)
            {
                case ConsoleKey.F2:
                    try
                    {

                        Console.Clear();

                        Console.BackgroundColor = ConsoleColor.Gray;
                        txtMgr.normal("=====LNX OS 1 INSTALLER=====\nLnxOS started installing \n\n");
                        Console.BackgroundColor = ConsoleColor.Blue;
                        txtMgr.normal("                        [---------------]");
                        txtMgr.normal("                     making directory strucutre");
                        Thread.Sleep(1000);
                        Console.Clear();
                        Directory.CreateDirectory("/mnt/LNXsys/System64");
                        Directory.CreateDirectory("/mnt/LNXsys/bin");
                        Directory.CreateDirectory("/mnt/LNXsys/Themes");
                        Directory.CreateDirectory("/mnt/Users");
                        Directory.CreateDirectory("/mnt/lnxsys/system64/host");
                        Directory.CreateDirectory("/mnt/ProgramsX64/ln-apps/explorer");
                        Directory.CreateDirectory("/mnt/LNXsys/Fonts");
                        //Directory.CreateDirectory("/mnt/ProgramsX64");
                        Directory.CreateDirectory("/mnt/LNXsys/drivers/appdata");

                        Console.BackgroundColor = ConsoleColor.Gray;
                        txtMgr.normal("=====LNX OS 1 INSTALLER=====\nLnx os is installing extra stuff\n\n");
                        Console.BackgroundColor = ConsoleColor.Blue;
                        txtMgr.normal("                        [####-----------]");
                        txtMgr.normal("                    installing fonts, wallpaper and cursor");
                        Thread.Sleep(1000);
                        Console.Clear();
                        File.WriteAllBytes("/mnt/LNXsys/System64/cursor.png", EmbeddedResource.ReadBytes("lnkrnl.resources.Cursor.png")); //1
                        File.WriteAllBytes("/mnt/LNXsys/System64/BootIcon.png", EmbeddedResource.ReadBytes("lnkrnl.resources.icon.png")); //2
                        File.WriteAllBytes("/mnt/LNXsys/Themes/nebula.png", EmbeddedResource.ReadBytes("lnkrnl.resources.aeropaper.png")); //3
                        File.WriteAllBytes("/mnt/LNXsys/Fonts/lol.ttf", EmbeddedResource.ReadBytes("lnkrnl.resources.comic.ttf")); // 4
                        Console.BackgroundColor = ConsoleColor.Gray;
                        txtMgr.normal("=====LNX OS 1 INSTALLER=====\nLNX Os is installing important stuff...\n\n");
                        Console.BackgroundColor = ConsoleColor.Blue;
                        txtMgr.normal("                        [#########-------]");
                        txtMgr.normal("                       installing extra png's");
                        Thread.Sleep(1000);
                        Console.Clear();
                        File.WriteAllBytes("/mnt/LNXsys/System64/test.wav", EmbeddedResource.ReadBytes("lnkrnl.resources.coolmusic.wav")); // 5
                        File.WriteAllBytes("/mnt/LNXsys/System64/error.png", EmbeddedResource.ReadBytes("lnkrnl.resources.error.png")); // 6
                        File.WriteAllBytes("/mnt/LNXsys/System64/warn.png", EmbeddedResource.ReadBytes("lnkrnl.resources.warn.png")); // 7
                        File.WriteAllBytes("/mnt/LNXsys/System64/info.png", EmbeddedResource.ReadBytes("lnkrnl.resources.info.png")); // 8
                        File.WriteAllBytes("/mnt/LNXsys/System64/host/users.png", EmbeddedResource.ReadBytes("lnkrnl.resources.uac.png")); //9
                        File.WriteAllBytes("/mnt/LNXsys/System64/host/comp.png", EmbeddedResource.ReadBytes("lnkrnl.resources.pc.png"));
                        File.WriteAllBytes("/mnt/LNXsys/System64/host/setts.png", EmbeddedResource.ReadBytes("lnkrnl.resources.pcsetts.png"));
                        File.WriteAllBytes("/mnt/ProgramsX64/ln-apps/explorer/icon.png", EmbeddedResource.ReadBytes("lnkrnl.resources.files.png"));
                        File.WriteAllBytes("/mnt/lnxsys/system64/host/exitbtton.png", EmbeddedResource.ReadBytes("lnkrnl.resources.xbutton.png"));
                        Console.Clear();
                        Console.BackgroundColor = ConsoleColor.Gray;
                        txtMgr.normal("=====LNX OS 1 INSTALLER=====\nalmost done\n\n");
                        Console.BackgroundColor = ConsoleColor.Blue;
                        txtMgr.normal("                         [#############--]");
                        txtMgr.normal("         installing bootloader, kernel and final resources");

                        File.WriteAllText("/mnt/lnxOSpage.lua", $"print(\"check install\")\n");
                        File.WriteAllText("/mnt/LNXsys/bin/about.lua", $"print(\"Made by jsplashh\")\nprint(\"Simple os but is good\")\nprint(\"Made by jsplashh \\nArchitecture and kernel: LN \")\n");
                        File.WriteAllText("/mnt/LNXsys/bin/ver.lua", $"print(\"On dev\")\n");
                        File.Create("/mnt/LNXsys/System64/instLuviz.lze");
                        File.Create("/mnt/Users/lnchck");
                        File.WriteAllText("/mnt/LNXsys/System64/instLuviz.lze", "[systeminstall] = true");
                        File.WriteAllBytes("/mnt/LNXsys/Fonts/mainfont.ttf", EmbeddedResource.ReadBytes("lnkrnl.resources.regular.ttf"));

                        File.WriteAllText("/mnt/LNXsys/System64/LunDos.ini", "[setup]\n");
                        File.WriteAllLines("/mnt/lnxsys/ntoskrnl.c", Library.ntoskrnl);
                        Nasm.Compile("/mnt/lnxsys/ntoskrnl.c", "/mnt/lnxsys/ntoskrnl.exe");
                        if(limine) 
                            LimineInstaller();
                        Console.Clear();
                        Console.BackgroundColor = ConsoleColor.Gray;
                        txtMgr.normal("=====LNX OS 1 INSTALLER=====\n\n\n");
                        Console.BackgroundColor = ConsoleColor.Blue;
                        txtMgr.normal("                         [##############-]");
                        txtMgr.normal("             lnxos needs to continue in 1920x1080x32 ");
                        //name
                        File.WriteAllText("/mnt/lnxsys/system64/instluviz.lze", "syst=2");
                        
                        rebootPrompt();
                        //part2();
                        Console.Clear();
                        txtMgr.normal("Installer part 1 is complete. Please reboot");
                        File.WriteAllText("/mnt/users/systemobee", "System is on obee currently");
                        LN_Message_Box.InfoMessageBox("INSTALLED", "LNXOS was installed on your computer\n When you press OK your Computer will reboot");
                        Power.Reboot();
                    }
                    catch
                    {
                        Console.Clear();
                        txtMgr.error("SYSTEM HALTED. Couldnt Setup your pc. Please restart and DO NOT REMOVE THE CD OR USB\nextra info: This may have happend because you didnt format your disk ");
                        UtilityLNX.halt();
                    }
                    break;
                case ConsoleKey.F3:
                    UtilityLNX.Format(1, "/mnt", StorageManager.PrimaryDevice);
                    break;
                case ConsoleKey.F4:
                    try
                    {
                        txtMgr.normal("Starting partitioning...");
                        UtilityLNX.createpart();
                    }
                    catch (Exception e)
                    {
                        Console.Clear();
                        txtMgr.warn("SYSTEM HALTED. could not partition your disk. Please restart and DO NOT REMOVE THE CD OR USB\n" + e.Message);
                        Power.Shutdown();
                    }
                    break;
                case ConsoleKey.F5:
                    File.AppendAllText("/mnt/LunDos.ini", $"username=Native_LN_COSMOS\n");
                    txtMgr.normal("Starting envoriment");
                    Console.BackgroundColor = ConsoleColor.Black;

                    return;
            }




        }
    }
    public static void part2()
    {
        // Canvas canvas = new Canvas(InterfaceDevice.target_display_ress.Width,InterfaceDevice.target_display_ress.Height,InterfaceDevice.target_display_ress.ColorDepth);
        // //Canvas.GetFullScreen();
        // Oobe1.Start();
        //LN_Message_Box.WarnMessageBox("NOTICE","Your Computer has LNXOS installed in it but is not setuup, Press OK to continue to obee");
        Console.CursorVisible = false;
        //bootscreen.launch("Preparing oobe...", 6000,Guinvas.canvas);
        Console.BackgroundColor = ConsoleColor.Blue;
        Console.Clear();
        Console.BackgroundColor = ConsoleColor.Gray;

        txtMgr.normal("=====LNX OS 1 OBEE=====\nObee will help you set up your computer and make it ready for use");
        Console.BackgroundColor = ConsoleColor.Blue;
        Console.Write("Type your name: ");
        string user = Console.ReadLine().Trim();
        File.AppendAllText("/mnt/LNXsys/System64/LunDos.ini", $"username={user}\n");
        Directory.CreateDirectory($"/mnt/Users/{user}");
        Directory.CreateDirectory($"/mnt/Users/{user}/Desktop");
        Directory.CreateDirectory($"/mnt/Users/{user}/Documents");
        Directory.CreateDirectory($"/mnt/Users/{user}/Downloads");
        Directory.CreateDirectory($"/mnt/Users/{user}/projects");
        //password
        Console.Write("Type your password or just press enter: ");
        string pas = Console.ReadLine().Trim();
        File.AppendAllText("/mnt/LNXsys/System64/LunDos.ini", $"password={pas}\n");
        bool selection1 = true;

        Console.Clear();
        while (true)
        {
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Gray;
            txtMgr.normal("=====LNX OS 1 OBEE=====\nObee will help you set up your computer and make it ready for use");
            Console.BackgroundColor = ConsoleColor.Blue;
            txtMgr.normal("To navigate through the menu Just press 1 or 2\n");
            txtMgr.normal("Do you want Gui on boot?");
            if (!selection1 == true)
            {
                Console.BackgroundColor = ConsoleColor.Blue;
                txtMgr.normal("Yes I want gui on boot");
                Console.BackgroundColor = ConsoleColor.Gray;
                txtMgr.normal("No i dont want gui on boot");
                Console.BackgroundColor = ConsoleColor.Blue;
                ConsoleKeyInfo key = Console.ReadKey(true);
                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        selection1 = true;
                        break;
                    case ConsoleKey.Enter:
                        File.AppendAllText("/mnt/LNXsys/System64/LunDos.ini", "GuiOnBoot=false\n");
                        part3();
                        break;
                }
            }
            else
            {

                Console.BackgroundColor = ConsoleColor.Gray;
                txtMgr.normal("Yes I want gui on boot");
                Console.BackgroundColor = ConsoleColor.Blue;
                txtMgr.normal("No i dont want gui on boot");
                ConsoleKeyInfo key = Console.ReadKey(true);
                switch (key.Key)
                {
                    case ConsoleKey.DownArrow:
                        selection1 = false;
                        break;
                    case ConsoleKey.Enter:
                        File.AppendAllText("/mnt/LNXsys/System64/LunDos.ini", "GuiOnBoot=true\n");
                        part3();
                        break;
                }
            }

        }
    }
    public static void part3()
    {
        bool selection1 = true;
        while (true)
        {
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Gray;
            txtMgr.normal("====LNX OS OBEE====\nObee will help you set up your computer and make it ready for use"); //third. Like why???
            Console.BackgroundColor = ConsoleColor.Blue;
            txtMgr.normal("To navigate through the menu Just press 1 or 2\n");
            txtMgr.normal("What font would you want for gui");
            if (!selection1 == true)
            {
                Console.BackgroundColor = ConsoleColor.Blue;
                txtMgr.normal("Regular font");
                Console.BackgroundColor = ConsoleColor.Gray;
                txtMgr.normal("Comic sans");
                Console.BackgroundColor = ConsoleColor.Blue;
                ConsoleKeyInfo key = Console.ReadKey(true);
                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        selection1 = true;
                        break;
                    case ConsoleKey.Enter:
                        File.AppendAllText("/mnt/LNXsys/system64/LunDos.ini", "font=ComicSans\nfontPath=/mnt/LNXsys/Fonts/lol.ttf\n");
                        part4();
                        break;

                }
            }
            else
            {
                Console.BackgroundColor = ConsoleColor.Gray;
                txtMgr.normal("Regular font");
                Console.BackgroundColor = ConsoleColor.Blue;
                txtMgr.normal("Comic sans");
                ConsoleKeyInfo key = Console.ReadKey(true);
                switch (key.Key)
                {
                    case ConsoleKey.DownArrow:
                        selection1 = false;
                        break;
                    case ConsoleKey.Enter:
                        File.AppendAllText("/mnt/LNXsys/system64/LunDos.ini", "font=Reg\nfontPath=/mnt/LNXsys/Fonts/mainfont.ttf\n");
                        part4();
                        break;
                }
            }
        }
    }
    public static void part4()
    {
        bool selection1 = true;
        while (true)
        {
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Gray;
            txtMgr.normal("====LNX OS OBEE====\nObee will help you set up your computer and make it ready for use");
            Console.BackgroundColor = ConsoleColor.Blue;
            txtMgr.normal("To navigate through the menu Just press 1 or 2\n");
            txtMgr.normal("Do you want to reboot?");
            if (!selection1 == true)
            {
                Console.BackgroundColor = ConsoleColor.Blue;
                txtMgr.normal("Yes, please reboot");
                Console.BackgroundColor = ConsoleColor.Gray;
                txtMgr.normal("No, just halt the computer");
                Console.BackgroundColor = ConsoleColor.Blue;
                ConsoleKeyInfo key = Console.ReadKey(true);
                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        selection1 = true;
                        break;
                    case ConsoleKey.Enter:

                         File.Delete("/mnt/lnxsys/system64/instluviz.lze");
                        UtilityLNX.halt();
                        break;

                }
            }
            else
            {
                Console.BackgroundColor = ConsoleColor.Gray;
                txtMgr.normal("Yes, please reboot");
                Console.BackgroundColor = ConsoleColor.Blue;
                txtMgr.normal("No, just halt the computer");
                ConsoleKeyInfo key = Console.ReadKey(true);
                switch (key.Key)
                {
                    case ConsoleKey.DownArrow:
                        selection1 = false;
                        break;
                    case ConsoleKey.Enter:
                        File.Delete("/mnt/lnxsys/system64/instluviz.lze");
                        Power.Reboot();
                        break;
                }
            }
        }

    }

    static public void RawInstall(byte[] File, ulong sect)
    {
        IBlockDevice? disk = StorageManager.PrimaryDevice;
        ulong sectorCount = (ulong)((File.Length + 511) / 512);

        if (File.Length % 512 != 0)
        {
            Array.Resize(ref File, (int)(sectorCount * 512));
        }


        disk.WriteBlock(sect, sectorCount, File);
    }
}