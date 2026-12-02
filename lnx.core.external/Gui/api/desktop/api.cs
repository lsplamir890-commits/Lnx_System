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
public class GuiApi
{
    static public bool isClicked = false;
    static public bool PressedArea(int X, int Y, int Width, int Height)
    {

        if (MouseManager.LeftButton && !isClicked)
        {
            if (new Rectangle(X, Y, Width, Height).Contains((int)MouseManager.X, (int)MouseManager.Y))
            {
                isClicked = true;
                return true;
            }
        }
        else if (!MouseManager.LeftButton && isClicked)
        {
            isClicked = false;
        }
        return false;
    }
    static public bool Hovering(int x, int y, int width, int height)
    {
        if(new Rectangle(x,y,width,height).Contains(MouseManager.X, MouseManager.Y))
        {
            return true;
        }
        return false;
    }   
    static public bool PressedOutsideArea(int X, int Y, int Width, int Height)
    {

        if (MouseManager.LeftButton && !isClicked)
        {
            if (!new Rectangle(X, Y, Width, Height).Contains((int)MouseManager.X, (int)MouseManager.Y))
            {
                return true;
            }
        }
        return false;
    }
    // static public ConsoleKeyInfo GetKey()
    // {
    //     KeyboardManager.TryReadKey(out KeyEvent? key);
    //         return key;
    
    // }
}


public class InputBox
{
    private Canvas _canvas;
    public string text = "";
    public bool isActive;
    public InputBox(Canvas canvas)
    {
        _canvas = canvas;
    }
    public void Draw(int x, int y, int width, int height,bool masking = false,string placeholdertxt = "Input box here")
    {
        Log.Write("FUCK MEEE");
        Color color = isActive ? Color.Gray : Color.DarkGray;
        _canvas.DrawFilledRectangle(color,x,y,width,height);
        // if(text.IsWhiteSpace())
        //     text = placeholdertxt;
        if(!masking)
            _canvas.DrawString(text,Desktop.fnt,Color.White,x,y);
        else
            _canvas.DrawString(new String('*', text.Length),Desktop.fnt,Color.White,x,y);
        if(GuiApi.PressedArea(x,y,width,height))
        {
            isActive = true;
        }
        if(GuiApi.PressedOutsideArea(x,y,width,height))
            isActive = false;
        if(!isActive)
            return;
      while(KeyboardManager.TryReadKey(out KeyEvent? key))
        {
        
            //Thread.Sleep(1000);
            switch(key.Key)
            {
                case Key.Backspace:
                    if(text != "")
                        text = text.Remove(text.Length - 1);
                return;
                case Key.Enter:
                return;

            }
            string BetterChar = key.KeyChar.ToString();
            
            text += BetterChar;

        }
        if(GuiApi.PressedArea(x,y,width,height))
        {
            isActive = true;
        }
        
        // if(!isActive) return text;
        // ConsoleKeyInfo keyInfo = Console.ReadKey(true);
        // if(keyInfo.Key == ConsoleKey.Enter)
        // {
        //     if (text.Length > 0)
        //     {
        //         text = text[..^1];
        //     }
        //     isActive = false;
        //     return text;
        // }
        // if(!char.IsControl(keyInfo.KeyChar))
        // {
        //     text += keyInfo.KeyChar;
        //     return text;
        // }
        // return text;
        // if(isActive)
        // {
        //     KeyEvent? key = GuiApi.GetKey();
        //     if(key.Key == Key.Backspace)
        //     {
        //         if(text != null)
        //             text = text.Remove(text.Length - 1, 1);
        //     }
        //     else if(key.Key == Key.Enter)
        //     {
        //         isActive = false;
        //         return text;
        //     }
        //     else if(key.Key == Key.Spacebar)
        //     {
        //         text += " ";
        //     }
        //     else
        //     {
        //         text += key.Key.ToString();
        //     }
        // }
        // return text;
    }
}
public class Button
{
    private Canvas _canvas;
    private bool ishovering = false;
    public Button(Canvas canvas)
    {
        _canvas = canvas;
    }
    public void Draw(string text,int x, int y, int width, int height,Color color, Action Do)
    {
        
        Color color1 = ishovering ? Color.DarkGray : color;
        
        if(GuiApi.Hovering(x,y,width,height))
        {
            ishovering = true;
        }
        else
        {
            ishovering = false;
        }
        _canvas.DrawFilledRectangle(color1,x,y,width,height);
        _canvas.DrawString(text,Desktop.fnt,Color.White,x,y);
        if(GuiApi.PressedArea(x,y,width,height))
        {
            Do();
        }
    }
}