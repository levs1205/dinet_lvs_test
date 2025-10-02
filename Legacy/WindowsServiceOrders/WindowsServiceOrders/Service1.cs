using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace WindowsServiceOrders
{
    public partial class Service1 : ServiceBase
    {
        private Timer _processingTimer;
        private static List<Order> _orders;
        private static int _orderIdCounter = 1;
        private static Random _random = new Random();

        public Service1()
        {
            InitializeComponent();
            InitializeOrders();
        }

        #region Métodos del Servicio de Windows

        protected override void OnStart(string[] args)
        {
            StartProcessing();
            LogMessage("Windows Service iniciado correctamente.");
        }

        protected override void OnStop()
        {
            StopProcessing();
            LogMessage("Windows Service detenido correctamente.");
        }

        #endregion

        #region Métodos para Modo Consola

        public void StartConsoleMode()
        {
            StartProcessing();
            LogMessage("Modo simulación iniciado. Procesando órdenes cada 30 segundos...");
        }

        public void StopConsoleMode()
        {
            StopProcessing();
            LogMessage("Modo simulación detenido.");
        }

        #endregion

        #region Lógica Principal

        private void InitializeOrders()
        {
            _orders = new List<Order>();
            
            // Crear algunas órdenes de ejemplo
            CreateSampleOrders();
            
            LogMessage($"Sistema inicializado con {_orders.Count} órdenes pendientes.");
        }

        private void CreateSampleOrders()
        {
            var products = new[]
            {
                "Laptop Dell", "Mouse Logitech", "Teclado Mecánico", "Monitor 24\"",
                "Audífonos Sony", "Webcam HD", "Tablet Samsung", "Impresora HP",
                "Disco SSD 1TB", "Memoria RAM 16GB"
            };

            // Crear 5 órdenes iniciales
            for (int i = 0; i < 5; i++)
            {
                var product = products[_random.Next(products.Length)];
                var quantity = _random.Next(1, 6);
                var price = _random.Next(50, 1500);
                
                _orders.Add(new Order(_orderIdCounter++, product, quantity, price));
            }
        }

        private void StartProcessing()
        {
            _processingTimer = new Timer(30000); // 30 segundos
            _processingTimer.Elapsed += ProcessOrders;
            _processingTimer.AutoReset = true;
            _processingTimer.Enabled = true;
        }

        private void StopProcessing()
        {
            if (_processingTimer != null)
            {
                _processingTimer.Stop();
                _processingTimer.Dispose();
                _processingTimer = null;
            }
        }

        private void ProcessOrders(object sender, ElapsedEventArgs e)
        {
            try
            {
                LogMessage("=== INICIANDO CICLO DE PROCESAMIENTO ===");
                
                // Crear nuevas órdenes ocasionalmente (30% de probabilidad)
                if (_random.Next(1, 101) <= 30)
                {
                    CreateRandomOrder();
                }

                // Obtener órdenes pendientes
                var pendingOrders = _orders.Where(o => !o.IsProcessed).ToList();
                
                if (pendingOrders.Count == 0)
                {
                    LogMessage("No hay órdenes pendientes para procesar.");
                    ShowOrdersSummary();
                    return;
                }

                LogMessage($"Encontradas {pendingOrders.Count} órdenes pendientes:");
                
                // Procesar una orden aleatoria (simular procesamiento selectivo)
                var orderToProcess = pendingOrders[_random.Next(pendingOrders.Count)];
                
                LogMessage($"  Procesando: {orderToProcess}");
                
                // Simular tiempo de procesamiento
                System.Threading.Thread.Sleep(1000);
                
                orderToProcess.MarkAsProcessed();
                
                LogMessage($"  ✓ Orden #{orderToProcess.Id} marcada como PROCESADA");
                LogMessage($"  Fecha de procesamiento: {orderToProcess.ProcessedDate:yyyy-MM-dd HH:mm:ss}");
                
                ShowOrdersSummary();
                
                LogMessage("=== CICLO DE PROCESAMIENTO COMPLETADO ===\n");
            }
            catch (Exception ex)
            {
                LogMessage($"ERROR durante el procesamiento: {ex.Message}");
            }
        }

        private void CreateRandomOrder()
        {
            var products = new[]
            {
                "Smartphone", "Cables USB", "Cargador Rápido", "Funda Protectora",
                "Batería Externa", "Soporte de Escritorio", "Hub USB", "Adaptador HDMI"
            };

            var product = products[_random.Next(products.Length)];
            var quantity = _random.Next(1, 4);
            var price = _random.Next(20, 500);
            
            var newOrder = new Order(_orderIdCounter++, product, quantity, price);
            _orders.Add(newOrder);
            
            LogMessage($"  ► Nueva orden creada: {newOrder}");
        }

        private void ShowOrdersSummary()
        {
            var processed = _orders.Count(o => o.IsProcessed);
            var pending = _orders.Count(o => !o.IsProcessed);
            var totalValue = _orders.Where(o => o.IsProcessed).Sum(o => o.Price * o.Quantity);
            
            LogMessage($"  RESUMEN: {_orders.Count} órdenes totales | {processed} procesadas | {pending} pendientes");
            LogMessage($"  Valor procesado: ${totalValue:F2}");
        }

        private void LogMessage(string message)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var logEntry = $"[{timestamp}] {message}";
            
            // En modo consola, escribir a la consola
            if (Environment.UserInteractive)
            {
                Console.WriteLine(logEntry);
            }
            
            // También escribir al Event Log para el servicio real
            try
            {
                EventLog.WriteEntry("WindowsServiceOrders", logEntry, EventLogEntryType.Information);
            }
            catch
            {
                // Ignorar errores del Event Log en modo consola
            }
        }

        #endregion
    }
}
