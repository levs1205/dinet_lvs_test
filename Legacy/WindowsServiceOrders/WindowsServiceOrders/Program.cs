using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace WindowsServiceOrders
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        static void Main(string[] args)
        {
            // Si se ejecuta desde la línea de comandos (modo debug/simulación)
            if (Environment.UserInteractive)
            {
                Console.WriteLine("=== WINDOWS SERVICE ORDERS - MODO SIMULACIÓN ===");
                Console.WriteLine("Escribe 'q' y presiona Enter para salir...\n");
                
                var service = new Service1();
                service.StartConsoleMode();
                
                // Esperar hasta que el usuario escriba 'q' y presione Enter
                Console.WriteLine("Escribe 'q' y presiona Enter para salir...");
                string input;
                do
                {
                    input = Console.ReadLine();
                } while (!string.Equals(input, "q", StringComparison.OrdinalIgnoreCase));
                
                service.StopConsoleMode();
                Console.WriteLine("Servicio detenido. Presiona Enter para salir...");
                Console.ReadLine();
            }
            else
            {
                // Ejecutar como servicio de Windows
                ServiceBase[] ServicesToRun;
                ServicesToRun = new ServiceBase[]
                {
                    new Service1()
                };
                ServiceBase.Run(ServicesToRun);
            }
        }
    }
}
