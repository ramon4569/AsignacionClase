using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AsignaciónClase;

namespace ReporteroDigital
{
    
    // --- CLASE DE INICIO DEL PROGRAMA ---
    class Program
    {
        // El método 'Main' es el punto de entrada de la aplicación.
        // Debe ser 'async Task' para poder usar 'await' dentro de él y ejecutar el código asíncrono.
        static async Task Main(string[] args)
        {
            // (Opcional: Cancelación)
            // 1. Se crea un 'CancellationTokenSource' (CTS). Este objeto es el que tiene
            // el poder de generar y enviar la señal de cancelación.
            var cts = new CancellationTokenSource();

            // Se crea una instancia de nuestra clase Reportero.
            var miReportero = new Reportero();

            // --- SUSCRIPCIÓN A LOS EVENTOS ---
            // Nos "suscribimos" a los eventos del reportero. Esto significa que definimos
            // qué código se ejecutará cuando el reportero dispare esos eventos.
            // Se usan 'expresiones lambda' (=>) como una forma corta de definir estos métodos.

            // Suscripción al evento que avisa cuando el reporte está completamente listo.
            miReportero.ReporteListo += (mensaje) =>
            {
                // Este código se ejecutará cuando se llame a 'ReporteListo.Invoke'.
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[AVISO]: {mensaje}");
                Console.ResetColor();
            };

            // (Opcional: Progreso) Suscripción al evento que notifica el progreso.
            miReportero.ProgresoDescarga += (progreso) =>
            {
                // Este código se ejecutará cada vez que se llame a 'ProgresoDescarga.Invoke'.
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(progreso);
                Console.ResetColor();
            };

            // (Opcional: Cancelación)
            // 2. Se inicia una tarea en segundo plano ('Task.Run') cuya única misión es
            // esperar a que el usuario presione una tecla.
            Task.Run(() =>
            {
                Console.ReadKey(true); // 'true' para no mostrar la tecla presionada en la consola.
                // Cuando el usuario presiona una tecla, se llama a 'cts.Cancel()'.
                // Esto envía la señal de cancelación a todos los tokens que el CTS haya generado.
                cts.Cancel();
            });


            // --- BLOQUE DE EJECUCIÓN Y MANEJO DE ERRORES ---
            // 'try-catch' es el mecanismo estándar de .NET para manejar errores de forma segura.
            try
            {
                // El bloque 'try' contiene el código que podría fallar.
                // Se llama al método principal y se espera ('await') a que termine.
                // 3. (Opcional: Cancelación) Se pasa el 'Token' del CTS. El token es el "mensajero"
                // que las tareas utilizan para saber si han sido canceladas.
                await miReportero.EnsamblarArticuloAsync(cts.Token);
            }
            // Los bloques 'catch' se ejecutan si ocurre un error específico dentro del 'try'.
            catch (OperationCanceledException)
            {
                // 4. (Opcional: Cancelación) Este bloque se activa si una tarea fue cancelada.
                // No se considera un error crítico, sino una terminación esperada por el usuario.
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n[CANCELADO]: El usuario ha cancelado la operación.");
                Console.ResetColor();
            }
            catch (ServidorNoDisponibleException ex)
            {
                // Este bloque se activa si se lanza nuestra excepción personalizada.
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR]: No se pudo generar el reporte. {ex.Message}");
                Console.ResetColor();
            }

            // Mensaje final para el usuario.
            Console.WriteLine("\nProceso terminado. Presiona una tecla para salir.");
        }
    }
}