using System;

namespace Proyecto3D
{
    class Program
    {
        static void Main(string[] args)
        {
            using (Game game = new Game(800, 600, "Componentes de la Computadora"))
            {
                game.Run(50.0); // Corre a 60 FPS
            }
        }
    }
}
