using System.Windows.Input;

namespace ComandasBarra
{
    /// <summary>
    /// Comando (ICommand) que guarda un método y lo ejecuta cuando alguien
    /// (como CampoBusqueda) llama a Execute
    /// </summary>
    public class ComandoSimple : ICommand
    {
        private readonly Action<object?> accion;

        public ComandoSimple(Action<object?> accion)
        {
            this.accion = accion;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            accion(parameter);
        }
    }
}