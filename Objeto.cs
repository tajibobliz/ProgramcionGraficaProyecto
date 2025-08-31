using System.Collections.Generic;

namespace Proyecto3D
{
    class Objetos
    {
        public string Nombre { get; set; }
        private List<Partes> partes = new List<Partes>();

        public Objetos(string nombre)
        {
            Nombre = nombre;
        }

        public void AgregarParte(Partes parte)
        {
            partes.Add(parte);
        }

        public Partes GetParte(string nombre)
        {
            return partes.Find(p => p.Nombre == nombre);
        }

        public void Dibujar()
        {
            foreach (var parte in partes)
                parte.Dibujar();
        }
    }
}
