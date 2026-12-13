using System.Windows.Media;

namespace ComandasBarra
{
    /// <summary>
    /// Una categoría de carta (Bebidas, Tostadas...) con su color
    /// </summary>
    public class Categoria
    {
        public string Nombre { get; }
        public Brush Color { get; }

        public Categoria(string nombre, Brush color)
        {
            Nombre = nombre;
            Color = color;
        }
    }
}