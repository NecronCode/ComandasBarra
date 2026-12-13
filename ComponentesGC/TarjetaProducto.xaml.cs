using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ComponentesGC
{
    /// <summary>
    /// Tarjeta de producto de la carta: foto, nombre, precio y un SelectorCantidad
    /// Cuando se pide al menos una unidad, se resalta con el color de su categoría
    /// y muestra las unidades y el subtotal
    /// </summary>
    public partial class TarjetaProducto : UserControl
    {
        public TarjetaProducto()
        {
            InitializeComponent();
        }

        // ================= Nombre (string, por defecto "Producto") =================
        public static readonly DependencyProperty NombreProperty =
            DependencyProperty.Register(
                nameof(Nombre),
                typeof(string),
                typeof(TarjetaProducto),
                new PropertyMetadata("Producto"));

        [Category("Tarjeta de producto")]
        [Description("Nombre del producto que se muestra en la tarjeta.")]
        public string Nombre
        {
            get { return (string)GetValue(NombreProperty); }
            set { SetValue(NombreProperty, value); }
        }

        // ================= Precio (decimal, por defecto 0, nunca negativo) =================
        public static readonly DependencyProperty PrecioProperty =
            DependencyProperty.Register(
                nameof(Precio),
                typeof(decimal),
                typeof(TarjetaProducto),
                new PropertyMetadata(0m, AlCambiarPrecio),
                ValidarPrecio);

        [Category("Tarjeta de producto")]
        [Description("Precio de una unidad, en euros. No puede ser negativo.")]
        public decimal Precio
        {
            get { return (decimal)GetValue(PrecioProperty); }
            set { SetValue(PrecioProperty, value); }
        }

        // ================= ColorCategoria (Brush, por defecto un gris) =================
        public static readonly DependencyProperty ColorCategoriaProperty =
            DependencyProperty.Register(
                nameof(ColorCategoria),
                typeof(Brush),
                typeof(TarjetaProducto),
                new PropertyMetadata(Brushes.Gray, AlCambiarColor));

        [Category("Tarjeta de producto")]
        [Description("Color de la categoría del producto (barra, borde e insignia).")]
        public Brush ColorCategoria
        {
            get { return (Brush)GetValue(ColorCategoriaProperty); }
            set { SetValue(ColorCategoriaProperty, value); }
        }

        // ================= Imagen (ImageSource, por defecto null: se ve el fondo neutro) =================
        public static readonly DependencyProperty ImagenProperty =
            DependencyProperty.Register(
                nameof(Imagen),
                typeof(ImageSource),
                typeof(TarjetaProducto),
                new PropertyMetadata(null, AlCambiarImagen));

        [Category("Tarjeta de producto")]
        [Description("Foto del producto. Si no hay foto se muestra un fondo neutro.")]
        public ImageSource? Imagen
        {
            get { return (ImageSource?)GetValue(ImagenProperty); }
            set { SetValue(ImagenProperty, value); }
        }

        // ================= Cantidad (int, por defecto 0, enlace en dos sentidos por defecto) =================

        // Es la cantidad del selector interno (están enlazadas en el XAML)
        public static readonly DependencyProperty CantidadProperty =
            DependencyProperty.Register(
                nameof(Cantidad),
                typeof(int),
                typeof(TarjetaProducto),
                new FrameworkPropertyMetadata(
                    0,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    AlCambiarCantidad));

        [Category("Tarjeta de producto")]
        [Description("Unidades pedidas. Es la cantidad del selector que hay dentro de la tarjeta.")]
        public int Cantidad
        {
            get { return (int)GetValue(CantidadProperty); }
            set { SetValue(CantidadProperty, value); }
        }

        // ================= Subtotal (decimal, SOLO LECTURA): Precio × Cantidad =================

        // Una propiedad de solo lectura necesita una "llave" (DependencyPropertyKey)
        // privada: solo la propia tarjeta puede cambiarla.
        private static readonly DependencyPropertyKey SubtotalPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(Subtotal),
                typeof(decimal),
                typeof(TarjetaProducto),
                new PropertyMetadata(0m));

        public static readonly DependencyProperty SubtotalProperty = SubtotalPropertyKey.DependencyProperty;

        [Category("Tarjeta de producto")]
        [Description("Precio × Cantidad. Solo lectura.")]
        public decimal Subtotal
        {
            get { return (decimal)GetValue(SubtotalProperty); }
        }

        // ================= VALIDACIÓN =================
        private static bool ValidarPrecio(object value)
        {
            return (decimal)value >= 0;
        }

        // ================= CALLBACKS =================
        private static void AlCambiarPrecio(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            TarjetaProducto tarjeta = (TarjetaProducto)d;
            tarjeta.ActualizarSubtotal();
        }

        private static void AlCambiarCantidad(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            TarjetaProducto tarjeta = (TarjetaProducto)d;
            tarjeta.ActualizarSubtotal();
            tarjeta.ActualizarAspecto();
        }

        private static void AlCambiarImagen(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            TarjetaProducto tarjeta = (TarjetaProducto)d;
            tarjeta.PincelFoto.ImageSource = (ImageSource?)e.NewValue;
        }

        private static void AlCambiarColor(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            TarjetaProducto tarjeta = (TarjetaProducto)d;
            tarjeta.ActualizarAspecto();
        }

        // ================= MÉTODOS PRIVADOS =================

        // Subtotal = Precio × Cantidad (se usa la llave porque la propiedad es de solo lectura)
        private void ActualizarSubtotal()
        {
            SetValue(SubtotalPropertyKey, Precio * Cantidad);
        }

        // Si hay unidades pedidas: borde con color, insignia y subtotal visibles
        // Si no hay ninguna: tarjeta normal
        private void ActualizarAspecto()
        {
            bool estaPedida = Cantidad > 0;

            if (estaPedida)
            {
                BordeTarjeta.BorderBrush = ColorCategoria;
                Insignia.Visibility = Visibility.Visible;
                TextoSubtotal.Visibility = Visibility.Visible;
            }
            else
            {
                BordeTarjeta.BorderBrush = Brushes.Transparent;
                Insignia.Visibility = Visibility.Collapsed;
                TextoSubtotal.Visibility = Visibility.Collapsed;
            }
        }
    }
}