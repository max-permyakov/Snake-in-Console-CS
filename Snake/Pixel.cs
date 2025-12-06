using System;
using static System.Console;

namespace Zmeika2
{
    public readonly struct Pixel
    {
        private const char PixelChar = '█';

        public Pixel(int x, int y, ConsoleColor color, int pixelSize = 3)
        {
            X = x;
            Y = y;
            Color = color;
            PixelSize = pixelSize;
        }

        public int X { get; }

        public int Y { get; }

        public ConsoleColor Color { get; }

        public int PixelSize { get; }

        public void Draw()
        {
            ForegroundColor = Color;
            
                    SetCursorPosition(X, Y);
                    Write(PixelChar);
                
            
        }

        public void Clear()
        {
           
                    SetCursorPosition(X, Y);
                    Write(' ');
                
            
        }
    }
}
