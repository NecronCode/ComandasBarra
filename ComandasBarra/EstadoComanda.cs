namespace ComandasBarra
{
    /// <summary>
    /// Datos de comanda que se guardan en un archivo JSON al cerrar la aplicación
    /// y se leen al abrirla
    /// </summary>
    public class EstadoComanda
    {
        // Número comensales
        public int Comensales { get; set; }

        // Cantidad pedida de cada producto: nombre del producto -> unidades
        public Dictionary<string, int> Cantidades { get; set; } = new Dictionary<string, int>();
    }
}