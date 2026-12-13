using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ComponentesGC
{
    /// <summary>
    /// Caja de búsqueda con lupa, texto de ayuda y botón para borrar
    /// No sabe nada de productos: al pulsar Intro avisa con el evento Buscar
    /// y ejecuta el comando BuscarCommand (si se le ha asignado)
    /// </summary>
    public partial class CampoBusqueda : UserControl
    {
        public CampoBusqueda()
        {
            InitializeComponent();
        }

        // ================= Texto (por defecto vacío, enlace en los dos sentidos) =================
        public static readonly DependencyProperty TextoProperty =
            DependencyProperty.Register(
                nameof(Texto),
                typeof(string),
                typeof(CampoBusqueda),
                new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        [Category("Campo de búsqueda")]
        [Description("Texto escrito en la caja de búsqueda.")]
        public string Texto
        {
            get { return (string)GetValue(TextoProperty); }
            set { SetValue(TextoProperty, value); }
        }

        // ================= TextoMarcador (texto de ayuda mientras la caja está vacía) =================
        public static readonly DependencyProperty TextoMarcadorProperty =
            DependencyProperty.Register(
                nameof(TextoMarcador),
                typeof(string),
                typeof(CampoBusqueda),
                new PropertyMetadata("Buscar..."));

        [Category("Campo de búsqueda")]
        [Description("Texto de ayuda que se muestra cuando la caja está vacía.")]
        public string TextoMarcador
        {
            get { return (string)GetValue(TextoMarcadorProperty); }
            set { SetValue(TextoMarcadorProperty, value); }
        }

        // ================= BuscarCommand (para el ViewModel) =================
        public static readonly DependencyProperty BuscarCommandProperty =
            DependencyProperty.Register(
                nameof(BuscarCommand),
                typeof(ICommand),
                typeof(CampoBusqueda),
                new PropertyMetadata(null));

        [Category("Campo de búsqueda")]
        [Description("Comando que se ejecuta al buscar. Recibe como parámetro el texto escrito.")]
        public ICommand? BuscarCommand
        {
            get { return (ICommand?)GetValue(BuscarCommandProperty); }
            set { SetValue(BuscarCommandProperty, value); }
        }

        // ================= EVENTO ENRUTADO: Buscar (Bubble, sin datos) =================
        public static readonly RoutedEvent BuscarEvent =
            EventManager.RegisterRoutedEvent(
                nameof(Buscar),
                RoutingStrategy.Bubble,
                typeof(RoutedEventHandler),   // sin datos: el texto está en la propiedad Texto
                typeof(CampoBusqueda));

        [Category("Campo de búsqueda")]
        [Description("Se produce al pulsar Intro. El texto buscado está en la propiedad Texto.")]
        public event RoutedEventHandler Buscar
        {
            add { AddHandler(BuscarEvent, value); }
            remove { RemoveHandler(BuscarEvent, value); }
        }

        // ================= Código interno =================

        // Lanza dos vías de aviso: el evento (para código-behind) y el comando (para el ViewModel)
        private void LanzarBusqueda()
        {
            RaiseEvent(new RoutedEventArgs(BuscarEvent));

            if (BuscarCommand != null && BuscarCommand.CanExecute(Texto))
            {
                BuscarCommand.Execute(Texto);
            }
        }

        // Evento interno del TextBox: al pulsar Intro se lanza la búsqueda
        private void CajaTexto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                LanzarBusqueda();
            }
        }

        // La «×» borra el texto, devuelve el foco a la caja y vuelve a buscar
        // (con texto vacío se ve toda la carta).
        private void BotonBorrar_Click(object sender, RoutedEventArgs e)
        {
            Texto = "";
            CajaTexto.Focus();
            LanzarBusqueda();
        }
    }
}