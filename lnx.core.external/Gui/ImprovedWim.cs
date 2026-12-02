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
using TrueDotBin.CosmosUtils.Graphics;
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

public class Window
{
    public Window(int width, int height, string name,MultiTasker tasker = null, int x = 100, int y = 100, bool active = true)
    {
        this.x = x;
        this.y = y;
        this.width = width;
        this.height = height;
        this.name = name;
        this.active = active;
        this.tasker = tasker;
    }
    #region Settings

    //public  Bitmap data {get;set;}
    //public static Bitmap test = new Bitmap(1920, 1080,[0xff], ColorDepth.ColorDepth32)
    //public   Stream state;
    public MultiTasker tasker { get; set; }
    public string name { get; set; }
    public bool open = true;
    public bool active { get; set; }
    public bool marked = false;
    public int width { get; set; }
    public int height { get; set; }
    public bool isDragging = false;
    public int x { get; set; }
    public int y { get; set; }
    #endregion

}
public class lunwm
{

    public static int Defx = 100;
    public static int Defy = 100;
    public Window winSetts;
    public static List<Window> windows;
    public static List<lunwm> ext2win = new List<lunwm>();
    public static int appsopen = 0;
    public static Png exButton = new Png("/mnt/lnxsys/system64/host/exitbtton.png");

    #region PRE WINDOW MANAGER
    public lunwm(string name, int windowWidth, int windowHeight, MultiTasker task = null)
    {
        windows = new List<Window>();
        winSetts = new Window(windowWidth, windowHeight, name,task);
        winSetts.width = windowWidth;
        winSetts.height = windowHeight;
        Defx += 100;
        Defy += 100;
    }
    public lunwm(Window win)
    {
        
        windows = new List<Window>();
        winSetts = new Window(win.width, win.height, win.name, win.tasker);
        
        winSetts.width = win.width;
        winSetts.height = win.height;
        Defx += 100;
        Defy += 100;
    }
    #endregion
    public static bool ActiveCheck(Window winSetts)
    {
        foreach (Window win in windows)
        {
            if (winSetts.active == true)
            {
                win.active = false;
                return true;
            }

        }
        return false;
    }
    public void Open()
    {
        winSetts.open = true;
    }
    public static void GenAllWins()
    {
        foreach(Window win in windows)
        {
            
            new lunwm(win).regWin(win);
            
        }
    }
    //Be carefull with this code, is the low level 
    //window manager
    #region WINDOW MANAGER

    // public  void init(Canvas c)
    // {

    //     //winSetts.data = new Bitmap(1920, 1080, EmbeddedResource.ReadBytes("lnkrnl.resources.rectangle.png") ,ColorDepth.ColorDepth32);
    //     c.DrawString("#REGION WINDOW MANAGER IS INIT", Desktop.fnt,Color.White,0,0);
    // }
    public static void allextwindowsbackgroundgen()
    {
        foreach(lunwm win in ext2win)
        {
            if(!win.winSetts.open) 
                win.draw(win.winSetts);
        }    
    } 
    public void regWin(Window winSettss)
    {
        //windows.Add(winSetts);
        // if (ActiveCheck(winSetts))
        // {
       lunwm window = new lunwm(winSettss);
       if(!winSettss.open) window.draw(winSettss);
        
        //     foreach (Window win in windows)
        //     {
        //         if(win != winSetts)
        //draw(Desktop.rect, winSetts);
        //     }
        // }
    }
    public void RemoveWin()
    {
        winSetts.tasker?.Disable();
        windows.Remove(winSetts);
    }
    public int offsetX;
    public int offsetY;
    public void draw(Window data)
    {
        winSetts = data;
        Color titleBar = data.active ? Color.FromArgb(41, 44, 60) : Color.FromArgb(41, 44, 60);

        if (data.isDragging == true)
        {

            //data.x = MouseManager.X - (data.width / 2);\
            data.x = MouseManager.X - offsetX;
            data.y = MouseManager.Y - offsetY;
            if (!MouseManager.LeftButton)
            {
                data.isDragging = false;
            }
        }
        //generate the actual WINDOW data, forexample: lunwm.Generate(500,500,"test");
        //Guinvas.canvas.DrawImage(c, data.x, data.y, data.width, data.height);
        //Guinvas.canvas.DrawNineSliced(c,data.x, data.y, data.width, data.height,110);
        Guinvas.canvas.DrawFilledRectangle(Color.FromArgb(35, 38, 52),data.x,data.y,data.width,data.height);
        Guinvas.canvas.DrawFilledRectangle(titleBar,data.x,data.y,data.width,20);
        
        Button ClBtt = new Button(Guinvas.canvas);
        ClBtt.Draw("X", data.x + data.width - 20,data.y,20,20,Color.FromArgb(231, 130, 132), ()=> {data.tasker.Disable();});
        //Guinvas.canvas.DrawImage(exButton,data.x + data.width - 20,data.y,20,20);
        Guinvas.canvas.DrawString(data.name, Desktop.fnt, Color.White, data.x, data.y);
        // Guinvas.canvas.DrawFilledRectangle(color,x,y,width,height);

        // if (GuiApi.PressedArea(data.x, data.y, data.width, data.height) && !data.active == true)
        // {
        //     data.active = true;
        // }
        // else if(GuiApi.PressedOutsideArea(data.x, data.y, data.width, data.height))
        //     data.active = false;
        if (GuiApi.PressedArea(data.x, data.y, data.width, 20))
        {
            offsetX = MouseManager.X - data.x;
            offsetY = MouseManager.Y - data.y;


            data.isDragging = true;

            return;
        }

    }
    //public static void DrawSys()
    #endregion
}