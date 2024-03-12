using Microsoft.Xna.Framework.Input;

namespace testing_eve_easier;

class Program
{
    static void Main(string[] args)
    {
        int width = 20;
        int height = 20;
        bool active = true;
        MouseState mouseState = Mouse.GetState();
        while (active)
        {
            //Console.Clear();
            int mouseX = 0;
            Console.WriteLine(Mouse.GetState().X);
            //char exit = Console.ReadKey().KeyChar;
            //if (exit == 'x')
            //{
            //    active = false;
            //}
            System.Threading.Thread.Sleep(150);
        }

    }
}

