using System.Numerics;
using System.Reflection;
using System.Threading;
using Microsoft.Xna.Framework.Input;

namespace Console_Mouse_Experiment;

class Program
{
    static void Main(string[] args)
    {
        int width = 20;
        int height = 20;
        bool active = true;
        while (active)
        {
            Draw(width, height);
            char exit = Console.ReadKey().KeyChar;
            if (exit=='x')
            {
                active = false;
            }
        }
    }
    static void Draw(int width, int height)
    {
        Console.Clear();
        Grid temp = new Grid(width/2, height/2);
        temp.Draw();
    }
}
class Grid
{
    public int width;
    public int height;
    public char[,] GridArray;
    public Grid(int h, int w)

    {
        width = w;
        height = h;
        GridArray = new char[width,height];
        MouseState mouseState = Mouse.GetState();
        Vector2 MousePos = new Vector2(mouseState.X, mouseState.Y);
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GridArray[x, y] = 'O';
            }
        }
        GridArray[width/2 + (mouseState.X / 1000), width/ 2 + (mouseState.Y / 700)] = 'X';
    }
    public void Draw()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Console.Write(GridArray[x, y]);
            }
            Console.WriteLine("\n");
        }
    }
}


