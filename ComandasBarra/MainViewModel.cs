using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows.Input;
using System.Windows.Media;

namespace ComandasBarra
{
    /// <summary>
    /// ViewModel de ventana principal: contiene datos y lógica de la comanda
    /// (carta, líneas, total, comensales, registro, búsqueda y guardado)
    /// No conoce ningún control de la ventana: la ventana se enlaza a él con Binding
    /// </summary>
    public class MainViewModel : ObjetoObservable
    {
        // Límites (deben coincidir con Maximo de los selectores en el XAML)
        private const int MaximoComensales = 12;
        private const int MaximoPorProducto = 20;

        // Archivo donde se guarda la comanda en curso
        private static readonly string RutaEstado = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ComandasBarra", "estado.json");

        // ================= Datos que ve la pantalla =================

        public ObservableCollection<Categoria> Categorias { get; } = new ObservableCollection<Categoria>();

        // Los 12 productos de la carta
        public ObservableCollection<ProductoCarta> Productos { get; } = new ObservableCollection<ProductoCarta>();

        // Solo productos con cantidad > 0 (las líneas de la comanda)
        public ObservableCollection<ProductoCarta> Lineas { get; } = new ObservableCollection<ProductoCarta>();

        private decimal total;
        public decimal Total
        {
            get { return total; }
            set { total = value; Avisar(nameof(Total)); }
        }

        private int unidades;
        public int Unidades
        {
            get { return unidades; }
            set { unidades = value; Avisar(nameof(Unidades)); }
        }

        private int comensales = 1;
        public int Comensales
        {
            get { return comensales; }
            set { comensales = value; Avisar(nameof(Comensales)); }
        }

        // Texto del registro de cambios (la línea más nueva arriba)
        private string registro = "";
        public string Registro
        {
            get { return registro; }
            set { registro = value; Avisar(nameof(Registro)); }
        }

        // Mensaje bajo el buscador: «2 resultado(s) para «bocadillo»»
        private string mensajeBusqueda = "";
        public string MensajeBusqueda
        {
            get { return mensajeBusqueda; }
            set { mensajeBusqueda = value; Avisar(nameof(MensajeBusqueda)); }
        }

        // Comando que ejecuta CampoBusqueda al pulsar Intro
        public ICommand BuscarCommand { get; }

        // ================= Constructor =================

        public MainViewModel()
        {
            BuscarCommand = new ComandoSimple(parametro => Buscar(parametro as string));

            CrearCarta();
            CargarEstado();
        }

        // Crea categorías y 12 productos
        private void CrearCarta()
        {
            Categoria bebidas = new Categoria("Bebidas", new SolidColorBrush(Color.FromRgb(0x0A, 0x6E, 0xB4)));
            Categoria tostadas = new Categoria("Tostadas", new SolidColorBrush(Color.FromRgb(0xE8, 0x96, 0x2E)));
            Categoria bocadillos = new Categoria("Bocadillos", new SolidColorBrush(Color.FromRgb(0x2B, 0xA5, 0x8B)));
            Categoria dulces = new Categoria("Dulces", new SolidColorBrush(Color.FromRgb(0xD0, 0x24, 0x6E)));

            Categorias.Add(bebidas);
            Categorias.Add(tostadas);
            Categorias.Add(bocadillos);
            Categorias.Add(dulces);

            Productos.Add(new ProductoCarta("Café solo", 1.10m, bebidas, "cafe-solo.jpg"));
            Productos.Add(new ProductoCarta("Café con leche", 1.30m, bebidas, "cafe-con-leche.jpg"));
            Productos.Add(new ProductoCarta("Chocolate caliente", 1.60m, bebidas, "chocolate-caliente.jpg"));
            Productos.Add(new ProductoCarta("Zumo de naranja", 2.00m, bebidas, "zumo-de-naranja.jpg"));
            Productos.Add(new ProductoCarta("Agua mineral", 0.80m, bebidas, "agua-mineral.jpg"));
            Productos.Add(new ProductoCarta("Tostada con tomate", 1.80m, tostadas, "tostada-con-tomate.jpg"));
            Productos.Add(new ProductoCarta("Mollete con aceite", 1.50m, tostadas, "mollete-con-aceite.jpg"));
            Productos.Add(new ProductoCarta("Bocadillo de jamón", 3.20m, bocadillos, "bocadillo-de-jamon.jpg"));
            Productos.Add(new ProductoCarta("Bocadillo de tortilla", 2.80m, bocadillos, "bocadillo-de-tortilla.jpg"));
            Productos.Add(new ProductoCarta("Croissant", 1.50m, dulces, "croissant.jpg"));
            Productos.Add(new ProductoCarta("Magdalena", 1.20m, dulces, "magdalena.jpg"));
            Productos.Add(new ProductoCarta("Tarta de chocolate", 2.50m, dulces, "tarta-de-chocolate.jpg"));

            // Cuando cambia la cantidad de cualquier producto, recalculamos la comanda
            foreach (ProductoCarta producto in Productos)
            {
                producto.PropertyChanged += Producto_PropertyChanged;
            }
        }

        private void Producto_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ProductoCarta.Cantidad))
            {
                ActualizarComanda();
            }
        }

        // Recalcula las líneas, el total y las unidades
        private void ActualizarComanda()
        {
            Lineas.Clear();
            decimal sumaTotal = 0;
            int sumaUnidades = 0;

            foreach (ProductoCarta producto in Productos)
            {
                if (producto.Cantidad > 0)
                {
                    Lineas.Add(producto);
                    sumaTotal += producto.Subtotal;
                    sumaUnidades += producto.Cantidad;
                }
            }

            Total = sumaTotal;
            Unidades = sumaUnidades;
        }

        // ================= Búsqueda =================

        // Se ejecuta desde BuscarCommand. Oculta los productos que no coinciden
        // con el nombre ni con la categoría y con texto vacío se ven todos
        private void Buscar(string? texto)
        {
            texto = (texto ?? "").Trim();

            int encontrados = 0;
            foreach (ProductoCarta producto in Productos)
            {
                bool coincide = texto == ""
                    || producto.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase)
                    || producto.Categoria.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase);

                producto.Visible = coincide;
                if (coincide)
                {
                    encontrados++;
                }
            }

            if (texto == "")
                MensajeBusqueda = "";
            else
                MensajeBusqueda = $"{encontrados} resultado(s) para «{texto}»";
        }

        // ================= Comanda =================

        // Vacía la comanda: todas las cantidades a 0 y comensales a 1
        public void NuevaComanda()
        {
            foreach (ProductoCarta producto in Productos)
            {
                producto.Cantidad = 0;
            }
            Comensales = 1;
        }

        public void AgregarRegistro(string producto, int antes, int despues)
        {
            string linea = $"{DateTime.Now:HH:mm} · {producto}: {antes} → {despues}";

            if (Registro == "")
                Registro = linea;
            else
                Registro = linea + Environment.NewLine + Registro;
        }

        // ================= Guardar y recuperar la comanda =================

        // Se llama al cerrar la ventana
        public void GuardarEstado()
        {
            try
            {
                EstadoComanda estado = new EstadoComanda();
                estado.Comensales = Comensales;
                foreach (ProductoCarta producto in Productos)
                {
                    if (producto.Cantidad > 0)
                    {
                        estado.Cantidades[producto.Nombre] = producto.Cantidad;
                    }
                }

                Directory.CreateDirectory(Path.GetDirectoryName(RutaEstado)!);
                File.WriteAllText(RutaEstado, JsonSerializer.Serialize(estado));
            }
            catch (Exception)
            {
                // Si no se puede guardar, la aplicación se cierra igual
            }
        }

        // Se llama al crear el ViewModel (al abrir la aplicación)
        private void CargarEstado()
        {
            try
            {
                if (!File.Exists(RutaEstado))
                    return;

                string texto = File.ReadAllText(RutaEstado);
                EstadoComanda? estado = JsonSerializer.Deserialize<EstadoComanda>(texto);
                if (estado == null)
                    return;

                Comensales = Math.Clamp(estado.Comensales, 1, MaximoComensales);

                foreach (ProductoCarta producto in Productos)
                {
                    if (estado.Cantidades.TryGetValue(producto.Nombre, out int cantidad))
                    {
                        producto.Cantidad = Math.Clamp(cantidad, 0, MaximoPorProducto);
                    }
                }
            }
            catch (Exception)
            {
                // Archivo dañado (JSON mal escrito, datos raros...): lo ignoramos
                // y la aplicación arranca con la comanda vacía
                NuevaComanda();
            }
        }
    }
}