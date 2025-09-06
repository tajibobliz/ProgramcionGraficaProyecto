using OpenTK.Graphics.OpenGL;
using OpenTK;
using System.Text.Json.Serialization;

namespace Proyecto3D
{
    class Partes
    {
        public string Nombre { get; set; } =string.Empty;
        public string Tipo { get; set; } = "Cubo";
        public float[] Dimensiones { get; set; }
        public float[] Posicion { get; set; }
        public float[] Rotacion { get; set; }
        public float[] Color { get; set; }

        private float[,] vertices;
        private Matrix4 transformacion = Matrix4.Identity;

        // Constructor manual
        public Partes(string nombre, float[,] vertices)
        {
            Nombre = nombre;
            this.vertices = vertices;
            Dimensiones = new float[3];
            Posicion = new float[] { 0, 0, 0 };
            Rotacion = new float[] { 0, 0, 0, 0 };
            Color = new float[] { 1, 0, 0 };
        }

        public Partes()
        {// necesario para JSON

            Dimensiones = new float[3];
            Posicion = new float[] { 0, 0, 0 };
            Rotacion = new float[] { 0, 0, 0, 0 };
            Color = new float[] { 1, 0, 0 };
            vertices = new float[0, 0];

        } 

        // 🔹 Construcción de la geometría
        public void ConstruirGeometria()
        {
            if (Tipo == "Cubo")
                vertices = Poligono.Cubo(Dimensiones[0], Dimensiones[1], Dimensiones[2]);
        }

        // 🔹 Rotación dinámica en tiempo real
        public void Rotar(float x, float y, float z, float angulo)
        {
            transformacion *= Matrix4.CreateFromAxisAngle(new Vector3(x, y, z), MathHelper.DegreesToRadians(angulo));
        }

        public void Dibujar()
        {
            GL.PushMatrix();

            // Traslación desde JSON
            GL.Translate(Posicion[0], Posicion[1], Posicion[2]);

            // Rotación inicial (definida en JSON)
            if (Rotacion != null && Rotacion.Length == 4)
                GL.Rotate(Rotacion[3], Rotacion[0], Rotacion[1], Rotacion[2]);

            // Rotaciones acumuladas (por teclado)
            GL.MultMatrix(ref transformacion);

            // Dibujar
            GL.Begin(PrimitiveType.Quads);
            GL.Color3(Color[0], Color[1], Color[2]);
            for (int i = 0; i < vertices.GetLength(0); i++)
                GL.Vertex3(vertices[i, 0], vertices[i, 1], vertices[i, 2]);
            GL.End();

            GL.PopMatrix();
        }
    }
}
