using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ComandasBarra
{
    /// <summary>
    /// Un producto de carta. Guarda sus datos y la cantidad que se ha pedido
    /// Las tarjetas de la pantalla se enlazan (Binding) a estos objetos
    /// </summary>
    public class ProductoCarta : ObjetoObservable
    {
        public string Nombre { get; }
        public decimal Precio { get; }
        public Categoria Categoria { get; }
        public ImageSource Imagen { get; }

        // Atajo para que la tarjeta pueda enlazar directamente el color
        public Brush ColorCategoria
        {
            get { return Categoria.Color; }
        }

        public ProductoCarta(string nombre, decimal precio, Categoria categoria, string archivoImagen)
        {
            Nombre = nombre;
            Precio = precio;
            Categoria = categoria;
            // Fotos en (carpeta Assets/Productos)
            Imagen = new BitmapImage(new Uri("pack://application:,,,/Assets/Productos/" + archivoImagen));
        }

        // Unidades pedidas. Cuando cambia, avisamos también del subtotal
        private int cantidad;
        public int Cantidad
        {
            get { return cantidad; }
            set
            {
                cantidad = value;
                Avisar(nameof(Cantidad));
                Avisar(nameof(Subtotal));
            }
        }

        // Precio × Cantidad (se usa en la lista de comanda)
        public decimal Subtotal
        {
            get { return Precio * Cantidad; }
        }

        // False, la tarjeta se oculta (lo usa el buscador)
        // Prefiero ocultar que quitar de la lista para que exista y no pierda su cantidad
        private bool visible = true;
        public bool Visible
        {
            get { return visible; }
            set
            {
                visible = value;
                Avisar(nameof(Visible));
            }
        }
    }
}