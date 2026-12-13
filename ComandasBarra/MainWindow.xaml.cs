using System.ComponentModel;
using System.Windows;

namespace ComandasBarra
{
    /// <summary>
    /// Ventana principal. Solo contiene código que depende de la ventana:
    /// recoger el evento de las tarjetas, botón «Nueva comanda» y guardar al cerrar
    /// Datos y lógica están en MainViewModel
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MainViewModel vm;

        // Mientras True, los cambios de cantidad no se apuntan en el registro
        // Empieza en True porque al abrir la aplicación se recupera la comanda guardada
        // y esos cambios no los hace el camarero
        private bool ignorarCambios = true;

        public MainWindow()
        {
            InitializeComponent();

            vm = new MainViewModel();
            DataContext = vm;   // a partir de aquí los Binding de la ventana usan el ViewModel
        }

        // La ventana ya se ha dibujado con la comanda recuperada: a partir de ahora
        // todos los cambios sí los hace el camarero
        private void Ventana_ContentRendered(object? sender, EventArgs e)
        {
            ignorarCambios = false;
        }

        // Manejador único para todas las tarjetas de la carta
        // Recibe el evento CantidadCambiada que sube desde SelectorCantidad de cada tarjeta
        private void Carta_CantidadCambiada(object sender, RoutedPropertyChangedEventArgs<int> e)
        {
            if (ignorarCambios)
                return;

            // e.OriginalSource es el selector que avisó y su DataContext es el producto de esa tarjeta
            FrameworkElement selector = (FrameworkElement)e.OriginalSource;
            ProductoCarta producto = (ProductoCarta)selector.DataContext;

            vm.AgregarRegistro(producto.Nombre, e.OldValue, e.NewValue);
        }

        // «Nueva comanda»: vacía la comanda y reinicia el selector de comensales
        private void NuevaComanda_Click(object sender, RoutedEventArgs e)
        {
            // Vaciar la comanda cambia las cantidades, pero eso no lo apunta el registro
            ignorarCambios = true;
            vm.NuevaComanda();
            ignorarCambios = false;

            SelectorComensales.Reiniciar();   // vuelve a su valor mínimo (1)
        }

        // Al cerrar se guarda la comanda en curso
        private void Ventana_Closing(object? sender, CancelEventArgs e)
        {
            vm.GuardarEstado();
        }
    }
}