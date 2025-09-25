using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsignaciónClase
{
    // --- DEFINICIÓN DE UNA EXCEPCIÓN PERSONALIZADA ---
    // Creamos nuestro propio tipo de error para manejar fallos de red de forma específica.
    // Hereda de la clase base 'Exception' para comportarse como un error estándar de .NET.
    public class ServidorNoDisponibleException : Exception
    {
        // El constructor simplemente pasa el mensaje de error a la clase base 'Exception'.
        public ServidorNoDisponibleException(string message) : base(message) { }
    }

}
