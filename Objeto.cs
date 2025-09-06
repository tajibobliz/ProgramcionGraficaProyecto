using System.Collections.Generic;
using System.Text.Json;
using System.IO;

namespace Proyecto3D
{
    class Objetos
    {
        public string Nombre { get; set; } =string.Empty;
        public List<Partes> Partes { get; set; } = new List<Partes>();

        public Objetos(string nombre)
        {
            Nombre = nombre;
        }

        public Objetos() { } // necesario para JSON

        public void AgregarParte(Partes parte)
        {
            Partes.Add(parte);
        }

        public Partes? GetParte(string nombre)
        {
            return Partes.Find(p => p.Nombre == nombre);
        }

        public void Dibujar()
        {
            foreach (var parte in Partes)
                parte.Dibujar();
        }

        // 🔹 Método: cargar desde JSON
        public static Objetos CargarDesdeJson(string ruta)
        {
            string json = File.ReadAllText(ruta);
            var objeto = JsonSerializer.Deserialize<Objetos>(json);
            if (objeto?.Partes != null)
            {
                // Construir geometría para cada parte
                foreach (var parte in objeto.Partes)
                    parte.ConstruirGeometria();
            }
            return objeto!;
        }
    }
}
