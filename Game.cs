using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;
using System.Drawing;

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

            // 🔹 Cargar computadora desde archivo JSON
            try
            {
                computadora = Objetos.CargarDesdeJson("Data/computadora.json");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al cargar JSON: " + ex.Message);
            }

        }

        protected override void OnResize(System.EventArgs e)
        {
            base.OnResize(e);
            GL.Viewport(0, 0, Width, Height);

            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadIdentity();

            float aspect = Width / (float)Height;
            Matrix4 perspective = Matrix4.CreatePerspectiveFieldOfView(
                MathHelper.PiOver4, aspect, 0.1f, 50f);
            GL.LoadMatrix(ref perspective);
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            if (Keyboard.GetState().IsKeyDown(Key.Escape))
                Exit();

        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadIdentity();

            // 🔹 Cámara (vista superior frontal)
            Matrix4 lookAt = Matrix4.LookAt(
                0, 2, 9,     // posición del ojo
                0, 1, 0,     // centro de la escena
                0, 1, 0      // vector "arriba"
            );
            GL.LoadMatrix(ref lookAt);

            // 🔹 Dibujar computadora
            computadora.Dibujar();

            SwapBuffers();
        }
    }
}
