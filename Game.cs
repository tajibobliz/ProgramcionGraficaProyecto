using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;
using System.Drawing;
using Color = System.Drawing.Color;

namespace Proyecto3D
{
    class Game : GameWindow
    {
        private Objetos computadora = null!;

        public Game(int width, int height, string title)
            : base(width, height, GraphicsMode.Default, title) { }

        protected override void OnLoad(System.EventArgs e)
        {
            base.OnLoad(e);

            GL.ClearColor(Color.Black);
            GL.Enable(EnableCap.DepthTest);

            // Crear los objetos 
            computadora = new Objetos("Computadora");

            // Crear las partes
            var monitor = new Partes("Monitor", Poligono.Cubo(2, 1.5f, 0.2f));
            var cpu = new Partes("CPU", Poligono.Cubo(1, 2, 0.5f));
            var teclado = new Partes("Teclado", Poligono.Cubo(2, 0.2f, 0.8f));
            var mouse = new Partes("Mouse", Poligono.Cubo(0.5f, 0.2f, 0.4f));

            // Posicionar las partes
            monitor.SetPosicion(0, 1.5f, 0);        // Centro, arriba
            cpu.SetPosicion(2.5f, 1.0f, 0);         // Derecha del monitor
            teclado.SetPosicion(0, 0.1f, -2.0f);    // Delante del monitor
            mouse.SetPosicion(1.5f, 0.1f, -2.0f);   // Al lado del teclado

            // Agregar las partes al objeto
            computadora.AgregarParte(monitor);
            computadora.AgregarParte(cpu);
            computadora.AgregarParte(teclado);
            computadora.AgregarParte(mouse);

            cpu.Rotar(0, 1, 0, 85); // Rotar el CPU
            mouse.Rotar(0, 1, 0, 85); // Rotar el mouse                        
        }

        protected override void OnResize(System.EventArgs e)
        {
            base.OnResize(e);
            GL.Viewport(0, 0, Width, Height);

            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadIdentity();

            float aspect = Width / (float)Height;
            Matrix4 perspective = Matrix4.CreatePerspectiveFieldOfView(
                MathHelper.PiOver4, aspect, 0.1f, 50f); // Reducir distancia máxima a 50
            GL.LoadMatrix(ref perspective);
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            if (Keyboard.GetState().IsKeyDown(Key.Escape))
                Exit();

            // Quitamos la rotación automática del monitor
            // computadora.GetParte("Monitor").Rotar(0, 1, 0, 1.0f);

            // Si quieres rotar solo con una tecla, puedes hacer:
            if (Keyboard.GetState().IsKeyDown(Key.R))
            {
                computadora.GetParte("Monitor").Rotar(0, 1, 0, 1.0f);
            }
            var cpu = computadora.GetParte("CPU");
            if (Keyboard.GetState().IsKeyDown(Key.C))
            {
                cpu.Rotar(0, 1, 0, 1.0f); // Rotar el CPU en el eje X
            }
            var mouse = computadora.GetParte("Mouse");
            if (Keyboard.GetState().IsKeyDown(Key.M))
            {
                mouse.Rotar(0, 1, 0, 1.0f); // Rotar el mouse en el eje Y
            }
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadIdentity();

            // Vista desde ángulo superior frontal
            Matrix4 lookAt = Matrix4.LookAt(
                0, 2, 9,     // eye position: arriba-derecha-atrás
                0, 1, 0,     // target position: centro de la escena
                0, 1, 0      // up vector
            );
            GL.LoadMatrix(ref lookAt);

            computadora.Dibujar();

            SwapBuffers();
        }





    }
}