using System.ComponentModel;

namespace ComandasBarra
{
    /// <summary>
    /// Clase base para objetos que se enlazan con la pantalla.
    /// Cuando una propiedad cambia, llamamos a Avisar("NombrePropiedad") y la pantalla se actualiza sola
    /// </summary>
    public class ObjetoObservable : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void Avisar(string nombrePropiedad)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombrePropiedad));
        }
    }
}