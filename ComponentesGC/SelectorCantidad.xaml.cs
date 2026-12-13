using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace ComponentesGC
{
    /// <summary>
    /// Control de usuario con un botón «−», un número y un botón «+»
    /// Sirve para elegir una cantidad entre Minimo y Maximo
    /// </summary>
    public partial class SelectorCantidad : UserControl
    {
        public SelectorCantidad()
        {
            InitializeComponent();
            // Deja los botones bien (activados/desactivados) desde el principio
            ActualizarBotones();
        }

        // ================= EVENTO ENRUTADO: CantidadCambiada =================

        // Tipo Bubble: sube por el árbol visual (selector -> tarjeta -> carta -> ventana),
        // así la ventana puede recogerlo con un solo manejador para todas las tarjetas
        public static readonly RoutedEvent CantidadCambiadaEvent = EventManager.RegisterRoutedEvent(
            name: "CantidadCambiada",
            routingStrategy: RoutingStrategy.Bubble,
            handlerType: typeof(RoutedPropertyChangedEventHandler<int>),
            ownerType: typeof(SelectorCantidad));

        [Category("Selector de cantidad")]
        [Description("Se produce cuando cambia Valor. Informa del valor anterior y del nuevo.")]
        public event RoutedPropertyChangedEventHandler<int> CantidadCambiada
        {
            add { AddHandler(CantidadCambiadaEvent, value); }
            remove { RemoveHandler(CantidadCambiadaEvent, value); }
        }

        // ================= PROPIEDAD DE DEPENDENCIA: Valor =================

        // La lógica está en los callbacks de más abajo
        public static readonly DependencyProperty ValorProperty =
            DependencyProperty.Register(
                nameof(Valor),
                typeof(int),
                typeof(SelectorCantidad),
                new FrameworkPropertyMetadata(
                    0,                                                  // valor por defecto
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, // enlace en dos sentidos
                    AlCambiarValor,                                     // se llama cuando cambia
                    CorregirValor));                                    // corrige si se sale de [Minimo, Maximo]

        [Category("Selector de cantidad")]
        [Description("Cantidad actual. Si se sale de [Minimo, Maximo] se corrige automáticamente.")]
        public int Valor
        {
            get { return (int)GetValue(ValorProperty); }
            set { SetValue(ValorProperty, value); }
        }

        // ================= PROPIEDAD DE DEPENDENCIA: Minimo (por defecto 0, nunca negativo) =================
        public static readonly DependencyProperty MinimoProperty =
            DependencyProperty.Register(
                nameof(Minimo),
                typeof(int),
                typeof(SelectorCantidad),
                new PropertyMetadata(0, AlCambiarLimite),
                ValidarMinimo);   // si devuelve false, WPF lanza una excepción

        [Category("Selector de cantidad")]
        [Description("Valor mínimo permitido. No puede ser negativo.")]
        public int Minimo
        {
            get { return (int)GetValue(MinimoProperty); }
            set { SetValue(MinimoProperty, value); }
        }

        // ================= PROPIEDAD DE DEPENDENCIA: Maximo (por defecto 10, mayor que 0) =================
        public static readonly DependencyProperty MaximoProperty =
            DependencyProperty.Register(
                nameof(Maximo),
                typeof(int),
                typeof(SelectorCantidad),
                new PropertyMetadata(10, AlCambiarLimite),
                ValidarMaximo);

        [Category("Selector de cantidad")]
        [Description("Valor máximo permitido. Debe ser mayor que 0.")]
        public int Maximo
        {
            get { return (int)GetValue(MaximoProperty); }
            set { SetValue(MaximoProperty, value); }
        }

        // ================= MÉTODO PÚBLICO: Reiniciar =================

        /// <summary>Devuelve el selector a su valor mínimo.</summary>
        public void Reiniciar()
        {
            Valor = Minimo;
        }

        // ================= VALIDACIÓN (rechaza el valor con una excepción) =================
        private static bool ValidarMinimo(object value)
        {
            int minimo = (int)value;
            return minimo >= 0;      // un negativo no vale
        }

        private static bool ValidarMaximo(object value)
        {
            int maximo = (int)value;
            return maximo > 0;       // tiene que ser mayor que 0
        }

        // ================= CORRECCIÓN (no da error: cambia el valor por uno válido) =================
        private static object CorregirValor(DependencyObject d, object valorRecibido)
        {
            SelectorCantidad selector = (SelectorCantidad)d;
            int valor = (int)valorRecibido;

            if (valor > selector.Maximo)
                valor = selector.Maximo;
            if (valor < selector.Minimo)
                valor = selector.Minimo;

            return valor;
        }

        // ================= CALLBACKS: lo que pasa cuando cambia una propiedad =================

        // Cambia Valor (lo haya cambiado un botón, un Binding o el código):
        // se actualizan los botones y se lanza el evento
        private static void AlCambiarValor(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            SelectorCantidad selector = (SelectorCantidad)d;

            selector.ActualizarBotones();

            RoutedPropertyChangedEventArgs<int> argumentos = new RoutedPropertyChangedEventArgs<int>(
                (int)e.OldValue,
                (int)e.NewValue,
                CantidadCambiadaEvent);
            selector.RaiseEvent(argumentos);
        }

        // Cambia Minimo o Maximo: Valor se vuelve a corregir y se actualizan los botones.
        private static void AlCambiarLimite(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            SelectorCantidad selector = (SelectorCantidad)d;

            selector.CoerceValue(ValorProperty);   // vuelve a llamar a CorregirValor
            selector.ActualizarBotones();
        }

        // ================= MÉTODOS PRIVADOS =================

        // «−» desactivado en el mínimo, «+» desactivado en el máximo
        private void ActualizarBotones()
        {
            BotonMenos.IsEnabled = Valor > Minimo;
            BotonMas.IsEnabled = Valor < Maximo;
        }

        private void BotonMenos_Click(object sender, RoutedEventArgs e)
        {
            Valor--;
        }

        private void BotonMas_Click(object sender, RoutedEventArgs e)
        {
            Valor++;
        }
    }
}