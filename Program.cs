using System;

namespace Proyecto3D
{
    class Program
    {
        static void Main(string[] args)
        {
            using (Game game = new Game(800, 600, "Computadora 3D"))
            {
                game.Run(60.0);
            }
        }
    }
}
