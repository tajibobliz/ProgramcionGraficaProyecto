namespace Proyecto3D
{
    class Poligono
    {
        //  Genera un cubo en coordenadas relativas
        public static float[,] Cubo(float ancho, float alto, float profundo)
        {
            float x = ancho / 2, y = alto / 2, z = profundo / 2;

            return new float[,]
            {
                {-x, -y, -z}, { x, -y, -z}, { x,  y, -z}, {-x,  y, -z}, // Trasera
                {-x, -y,  z}, { x, -y,  z}, { x,  y,  z}, {-x,  y,  z}, // Delantera
                {-x, -y, -z}, {-x,  y, -z}, {-x,  y,  z}, {-x, -y,  z}, // Izquierda
                { x, -y, -z}, { x,  y, -z}, { x,  y,  z}, { x, -y,  z}, // Derecha
                {-x, -y, -z}, {-x, -y,  z}, { x, -y,  z}, { x, -y, -z}, // Abajo
                {-x,  y, -z}, {-x,  y,  z}, { x,  y,  z}, { x,  y, -z}  // Arriba
            };
        }
    }
}
