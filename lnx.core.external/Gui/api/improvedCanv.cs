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
namespace lnkrnl.win.gui;
public class ImprovedCanv
{
    private static Canvas _c = Guinvas.canvas;
    
    public static void DrawString(string text,Font font, Color color, int x, int y, Window win)
    {
        _c.DrawString(text,font,color,win.x + x,win.y + y);
    }
    public static void DrawFilledRectangle(Color color,int x, int y,int Width ,int height,Window win)
    {
        _c.DrawFilledRectangle(color, win.x + x, win.y + y, Width,height);
    }
    public static void DrawInputBox(InputBox box, int x, int y, int width, int height, Window win, bool masking = true)
    {
        box.Draw(win.x + x,win.y + y,width,height,masking);
    }
    public static void DrawButton(Button box,string text, int x, int y, int width, int height,Color color, Action act, Window win)
    {
        box.Draw(text,win.x + x,win.y + y,width,height,color,act);
    }
    public static void DrawImage(Image image, int x, int y, int width, int height, byte opacity = 255)
    {
       _c.DrawImage(image,x,y,width,height, opacity);
    }

}