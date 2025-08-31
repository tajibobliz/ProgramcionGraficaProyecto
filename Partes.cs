using OpenTK.Graphics.OpenGL;
using OpenTK;

namespace Proyecto3D
{
    class Partes
    {
        public string Nombre { get; set; }
        private float[,] vertices;
        private Matrix4 transformacion = Matrix4.Identity;
        private Vector3 posicion = Vector3.Zero;
        public Partes(string nombre, float[,] vertices)
        {
            Nombre = nombre;
            this.vertices = vertices;
        }
        // Agrega este método a la clase Partes
        public void SetPosicion(float x, float y, float z)
        {
            this.posicion = new Vector3(x, y, z);
            // Si necesitas actualizar la matriz de transformación, hazlo aquí
        }
        public void Rotar(float x, float y, float z, float angulo)
        {
            transformacion *= Matrix4.CreateFromAxisAngle(new Vector3(x, y, z), MathHelper.DegreesToRadians(angulo));
        }

        public void Dibujar()
        {
            GL.PushMatrix();

            // Primero aplicar la traslación a la posición deseada
            GL.Translate(posicion);

            // Luego aplicar la rotación
            GL.MultMatrix(ref transformacion);

            GL.Begin(PrimitiveType.Quads);
            for (int i = 0; i < vertices.GetLength(0); i++)
            {
                // Asignar colores diferentes según el nombre de la parte
                switch (Nombre)
                {
                    case "Monitor":
                        GL.Color3(0.0f, 0.0f, 1.0f); // Azul
                        break;
                    case "CPU":
                        GL.Color3(0.5f, 0.5f, 0.5f); // Gris
                        break;
                    case "Teclado":
                        GL.Color3(0.1f, 0.1f, 0.1f); // Negro oscuro
                        break;
                    case "Mouse":
                        GL.Color3(0.9f, 0.9f, 0.9f); // Blanco
                        break;
                    default:
                        GL.Color3(1.0f, 0.0f, 0.0f); // Rojo (para partes no identificadas)
                        break;
                }
                GL.Vertex3(vertices[i, 0], vertices[i, 1], vertices[i, 2]);
            }
            GL.End();

            GL.PopMatrix();
        }
    }
}
