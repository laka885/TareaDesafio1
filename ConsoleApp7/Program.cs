using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PeriodicoDigitalRD
{
    // --- MODELOS DE DATOS ---
    public class ArticuloNoticia
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string ImagenUrl { get; set; }
        public string Analisis { get; set; }
        public DateTime FechaEnsamblado { get; set; }
        public bool EsExitoso { get; set; }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            Console.Title = "Ensamblador de Noticias - Edición Digital RD";
            Console.WriteLine(" INICIANDO SISTEMA DE ENSAMBLAJE PARALELO...");
            Console.WriteLine("=============================================\n");

            var motor = new MotorNoticias();

            // Simulamos una lista de 5 IDs de noticias para procesar
            List<int> idsParaProcesar = Enumerable.Range(101, 5).ToList();

            // Ejecución masiva
            await motor.ProcesarLoteNoticiasAsync(idsParaProcesar);

            Console.WriteLine("\n=============================================");
            Console.WriteLine("Proceso finalizado. Presione cualquier tecla para salir.");
            Console.ReadKey();
        }
    }

    public class MotorNoticias
    {
        private readonly Random _random = new Random();

        public async Task ProcesarLoteNoticiasAsync(List<int> ids)
        {
            // Ejecutamos todos los ensamblajes en paralelo
            var tareas = ids.Select(id => EnsamblarNoticiaResilienteAsync(id));

            var resultados = await Task.WhenAll(tareas);

            int exitos = resultados.Count(r => r.EsExitoso);
            Console.WriteLine($"\nRESUMEN: {exitos} noticias procesadas correctamente.");
        }

        private async Task<ArticuloNoticia> EnsamblarNoticiaResilienteAsync(int id)
        {
            try
            {
                // Requisito Crítico: VELOCIDAD (Tareas en paralelo)
                var tareaTexto = ObtenerTextoAsync(id);
                var tareaImagen = ObtenerImagenAsync(id);
                var tareaAnalisis = ObtenerAnalisisAsync(id);

                // Esperamos a que todas las fuentes respondan
                await Task.WhenAll(tareaTexto, tareaImagen, tareaAnalisis);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[NOTICIA {id}] ✅ Ensamblada con éxito.");
                Console.ResetColor();

                return new ArticuloNoticia
                {
                    Id = id,
                    Titulo = tareaTexto.Result,
                    ImagenUrl = tareaImagen.Result,
                    Analisis = tareaAnalisis.Result,
                    FechaEnsamblado = DateTime.Now,
                    EsExitoso = true
                };
            }
            catch (Exception ex)
            {
                // Requisito Crítico: RESISTENCIA A FALLOS
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[NOTICIA {id}] ❌ Falló debido a: {ex.Message}");
                Console.ResetColor();

                return new ArticuloNoticia { Id = id, EsExitoso = false };
            }
        }

        // --- SIMULACIÓN DE FUENTES DE DATOS (RED) ---

        private async Task<string> ObtenerTextoAsync(int id)
        {
            await Task.Delay(_random.Next(500, 1500)); // Simula latencia
            return $"Titular de la noticia #{id} sobre tecnología en RD.";
        }

        private async Task<string> ObtenerImagenAsync(int id)
        {
            await Task.Delay(_random.Next(1000, 2500));

            // Simulación de fallo de red aleatorio (30% de probabilidad)
            if (_random.Next(1, 11) > 7)
                throw new Exception("Error de conexión con el servidor de imágenes.");

            return $"https://cdn.periodico.do/archivo/foto_{id}.png";
        }

        private async Task<string> ObtenerAnalisisAsync(int id)
        {
            await Task.Delay(_random.Next(200, 800));
            return "Sentimiento Positivo / Alta Relevancia";
        }
    }
}