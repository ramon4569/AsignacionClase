using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsignaciónClase
{
    // --- CLASE PRINCIPAL DE LA LÓGICA ---
    // La clase 'Reportero' encapsula toda la funcionalidad de descarga, análisis y notificación.
    public class Reportero
    {
        // --- DEFINICIÓN DE EVENTOS ---
        // Un 'event' es un mecanismo para que una clase notifique a otras clases que algo ha sucedido.
        // Se usa 'Action<string>' para definir que el evento llevará consigo un mensaje de texto (string).

        // Evento que se disparará UNA SOLA VEZ cuando el artículo esté completamente ensamblado.
        public event Action<string> ReporteListo;

        // Evento (del punto opcional) que se disparará MÚLTIPLES VECES para reportar el progreso.
        public event Action<string> ProgresoDescarga;


        // --- MÉTODO ORQUESTADOR ASÍNCRONO ---
        // Este es el método principal que organiza y ejecuta todas las demás tareas.
        // Es 'async' para poder usar 'await' dentro de él.
        // Recibe un 'CancellationToken' para que la operación completa pueda ser cancelada desde fuera.
        public async Task EnsamblarArticuloAsync(CancellationToken token)
        {
            Console.WriteLine("Iniciando proceso del Reportero Digital (presiona cualquier tecla para cancelar)...");

            // (Opcional: Cancelación)
            // Es una buena práctica comprobar si la cancelación ya fue solicitada ANTES de empezar cualquier trabajo pesado.
            // Si ya se canceló, este método lanzará una 'OperationCanceledException' inmediatamente.
            token.ThrowIfCancellationRequested();

            // --- EJECUCIÓN DE TAREAS EN PARALELO ---
            // Iniciamos las tareas de descarga. OJO: NO usamos 'await' aquí.
            // Al no usar 'await', las tareas empiezan a ejecutarse en segundo plano inmediatamente,
            // permitiendo que ambas se ejecuten al mismo tiempo (en paralelo).
            Task<string> tareaTexto = DownloadArticleTextAsync(token);
            Task<List<string>> tareaImagenes = DownloadImageUrlsAsync(token);

            // --- ESPERA SIMULTÁNEA ---
            // 'Task.WhenAll' crea una nueva tarea que solo se completará cuando TODAS las tareas
            // de la lista (tareaTexto y tareaImagenes) hayan terminado.
            // El 'await' aquí pausa la ejecución de 'EnsamblarArticuloAsync' hasta que eso ocurra.
            await Task.WhenAll(tareaTexto, tareaImagenes);

            // Una vez que 'Task.WhenAll' ha terminado, sabemos que los resultados están listos.
            Console.WriteLine("-> Descargas de texto e imágenes finalizadas.");

            // Obtenemos los resultados de las tareas ya completadas.
            // Usar 'await' en una tarea ya completada devuelve el resultado instantáneamente.
            string textoArticulo = await tareaTexto;
            List<string> urlsImagenes = await tareaImagenes;

            // --- EJECUCIÓN DE TAREA SECUENCIAL ---
            // Esta tarea depende del resultado de una de las anteriores (el texto),
            // por lo que debe ejecutarse después de que las descargas hayan terminado.
            string palabraClave = await AnalyzeKeywordAsync(textoArticulo, token);
            Console.WriteLine("-> Análisis de contenido finalizado.");

            // --- ENSAMBLAJE Y PUBLICACIÓN DEL RESULTADO FINAL ---
            // Se imprime el artículo completo en la consola.
            Console.WriteLine("\n--- ARTÍCULO ENSAMBLADO ---");
            Console.WriteLine($"PALABRA CLAVE: {palabraClave}");
            Console.WriteLine($"TEXTO: {textoArticulo}");
            Console.WriteLine("IMÁGENES:");
            // 'ForEach' es una forma corta de recorrer una lista y ejecutar una acción por cada elemento.
            urlsImagenes.ForEach(url => Console.WriteLine($"- {url}"));
            Console.WriteLine("---------------------------\n");

            // --- INVOCACIÓN DEL EVENTO DE FINALIZACIÓN ---
            // Se dispara el evento 'ReporteListo' para notificar a cualquier suscriptor que el trabajo ha terminado.
            // El operador '?.' (null-conditional) previene un error si no hay ningún suscriptor.
            ReporteListo?.Invoke($"El reporte sobre '{palabraClave}' está listo.");
        }

        // --- MÉTODOS ASÍNCRONOS AUXILIARES ---
        // Estos métodos simulan operaciones largas como llamadas a red o procesamiento intensivo.

        // Simula la descarga del texto (dura 2 segundos en total).
        private async Task<string> DownloadArticleTextAsync(CancellationToken token)
        {
            // (Opcional: Progreso)
            // Se usa un bucle para dividir la tarea en partes y poder reportar el progreso.
            for (int i = 1; i <= 4; i++)
            {
                // (Opcional: Cancelación) Se verifica en cada paso si se ha solicitado la cancelación.
                token.ThrowIfCancellationRequested();

                // (Opcional: Progreso) Se invoca el evento de progreso para notificar el avance.
                ProgresoDescarga?.Invoke($"Descargando texto... {i * 25}%");

                // (Opcional: Cancelación) 'Task.Delay' con un token se detendrá automáticamente
                // si se recibe la señal de cancelación, lanzando 'OperationCanceledException'.
                await Task.Delay(500, token); // 4 * 500ms = 2000ms
            }

            // Simulación de un fallo aleatorio (1 de 4 veces).
            if (new Random().Next(0, 4) == 0)
            {
                // Si falla, se lanza nuestra excepción personalizada.
                throw new ServidorNoDisponibleException("El servidor de artículos no responde.");
            }

            // Si todo va bien, se devuelve el resultado.
            return "Avances en la inteligencia artificial están transformando la tecnología moderna...";
        }

        // Simula la descarga de URLs de imágenes (dura 3 segundos en total).
        private async Task<List<string>> DownloadImageUrlsAsync(CancellationToken token)
        {
            for (int i = 1; i <= 5; i++)
            {
                token.ThrowIfCancellationRequested();
                ProgresoDescarga?.Invoke($"Descargando imágenes... {i * 20}%");
                await Task.Delay(600, token); // 5 * 600ms = 3000ms
            }
            return new List<string> { "ia.jpg", "grafico.png" };
        }

        // Simula un análisis de CPU (dura 1.5 segundos).
        private async Task<string> AnalyzeKeywordAsync(string articleText, CancellationToken token)
        {
            ProgresoDescarga?.Invoke("Analizando texto...");
            await Task.Delay(1500, token);
            return "Inteligencia Artificial";
        }
    }
}
