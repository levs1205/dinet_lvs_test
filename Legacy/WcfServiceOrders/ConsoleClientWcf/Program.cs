using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Runtime.Serialization;

namespace ConsoleClientWcf
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Cliente WCF - Sistema de Órdenes de Compra ===");
            Console.WriteLine();

            try
            {
                Console.WriteLine("Seleccione el método de conexión:");
                Console.WriteLine("1. Configuración programática (recomendado)");
                Console.WriteLine("2. Configuración desde App.config");
                Console.Write("Opción (1-2): ");
                
                string opcion = Console.ReadLine();
                Console.WriteLine();

                // Crear una orden de compra
                var nuevaOrden = CrearOrdenEjemplo();
                
                // Mostrar los datos que se van a enviar
                Console.WriteLine("=== DATOS DE LA ORDEN A REGISTRAR ===");
                MostrarDetallesOrden(nuevaOrden);
                Console.WriteLine();
                Console.WriteLine("=== LLAMADA REAL AL SERVICIO WCF ===");
                Console.WriteLine("Llamando al método RegistrarOrden...");

                if (opcion == "1" || string.IsNullOrEmpty(opcion))
                {
                    // Opción 1: Configuración programática
                    LlamarServicioConConfiguracionProgramatica(nuevaOrden);
                }
                else if (opcion == "2")
                {
                    // Opción 2: Configuración desde App.config
                    LlamarServicioConAppConfig(nuevaOrden);
                }
                else
                {
                    Console.WriteLine("Opción no válida. Usando configuración programática...");
                    LlamarServicioConConfiguracionProgramatica(nuevaOrden);
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error inesperado en el cliente:");
                Console.WriteLine(ex.Message);
                Console.ResetColor();
            }

            Console.WriteLine();
            Console.WriteLine("Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }

        // Método para llamar al servicio con configuración programática
        private static void LlamarServicioConConfiguracionProgramatica(OrdenMockup nuevaOrden)
        {
            Console.WriteLine("🔧 Configuración programática");
            Console.WriteLine("Conectando al endpoint: http://localhost:57470/svrOrden.svc");
            Console.WriteLine();

            var binding = new BasicHttpBinding
            {
                CloseTimeout = TimeSpan.FromMinutes(1),
                OpenTimeout = TimeSpan.FromMinutes(1),
                ReceiveTimeout = TimeSpan.FromMinutes(10),
                SendTimeout = TimeSpan.FromMinutes(1),
                AllowCookies = false,
                BypassProxyOnLocal = false,
                HostNameComparisonMode = HostNameComparisonMode.StrongWildcard,
                MessageEncoding = WSMessageEncoding.Text,
                TextEncoding = Encoding.UTF8,
                UseDefaultWebProxy = true
            };

            var endpoint = new EndpointAddress("http://localhost:57470/svrOrden.svc");
            
            if (EjecutarLlamadaAlServicio(binding, endpoint, nuevaOrden))
            {
                Console.WriteLine("✅ Conexión exitosa!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ No se pudo conectar al servicio");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine("💡 Instrucciones para ejecutar el servicio:");
                Console.WriteLine("1. Abre WcfServiceOrders.sln en Visual Studio");
                Console.WriteLine("2. Clic derecho en 'WcfServiceOrders' → 'Set as StartUp Project'");
                Console.WriteLine("3. Presiona F5 para ejecutar con IIS Express");
                Console.WriteLine("4. Verifica que el servicio esté corriendo en puerto 57470");
            }
        }

        // Método para llamar al servicio con configuración desde App.config
        private static void LlamarServicioConAppConfig(OrdenMockup nuevaOrden)
        {
            try
            {
                Console.WriteLine("📄 Configuración desde App.config");
                Console.WriteLine("Endpoint: BasicHttpBinding_IService1 (http://localhost:57470/svrOrden.svc)");
                Console.WriteLine();

                using (var channelFactory = new ChannelFactory<IService1>("BasicHttpBinding_IService1"))
                {
                    EjecutarLlamadaConChannelFactory(channelFactory, nuevaOrden);
                    Console.WriteLine("✅ Conexión exitosa con App.config!");
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Error con App.config");
                Console.ResetColor();
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine();
                Console.WriteLine("Intentando con configuración programática...");
                Console.WriteLine();
                
                LlamarServicioConConfiguracionProgramatica(nuevaOrden);
            }
        }

        // Método para ejecutar la llamada al servicio con binding y endpoint específicos
        private static bool EjecutarLlamadaAlServicio(BasicHttpBinding binding, EndpointAddress endpoint, OrdenMockup nuevaOrden)
        {
            try
            {
                using (var channelFactory = new ChannelFactory<IService1>(binding, endpoint))
                {
                    EjecutarLlamadaConChannelFactory(channelFactory, nuevaOrden);
                    return true; // Éxito
                }
            }
            catch (Exception)
            {
                return false; // Falló
            }
        }

        // Método común para ejecutar la llamada al servicio
        private static void EjecutarLlamadaConChannelFactory(ChannelFactory<IService1> channelFactory, OrdenMockup nuevaOrden)
        {
            try
            {
                // Crear el proxy del servicio
                var serviceProxy = channelFactory.CreateChannel();
                
                // Convertir la orden del cliente al formato del servicio usando clases con nombres exactos
                var orden = ConvertirOrdenAServicio(nuevaOrden);
                
                Console.WriteLine("📡 Enviando orden al servicio...");
                
                // Llamada real al servicio
                var respuesta = serviceProxy.RegistrarOrden(orden);
                
                // Mostrar la respuesta real del servicio
                MostrarRespuestaServicio(respuesta);
                
                // Cerrar el channel correctamente
                var communicationObject = serviceProxy as ICommunicationObject;
                if (communicationObject != null)
                {
                    if (communicationObject.State == CommunicationState.Faulted)
                    {
                        communicationObject.Abort();
                    }
                    else
                    {
                        communicationObject.Close();
                    }
                }
            }
            catch (FaultException<string> faultEx)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("✗ ERROR ESPECÍFICO DEL SERVICIO");
                Console.ResetColor();
                Console.WriteLine($"Fault Exception: {faultEx.Detail}");
                Console.WriteLine($"Razón: {faultEx.Reason}");
            }
            catch (FaultException faultEx)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("✗ ERROR DEL SERVICIO");
                Console.ResetColor();
                Console.WriteLine($"El servicio retornó un error: {faultEx.Message}");
                if (faultEx.InnerException != null)
                {
                    Console.WriteLine($"Error interno: {faultEx.InnerException.Message}");
                }
            }
            catch (TimeoutException timeoutEx)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("✗ ERROR DE TIMEOUT");
                Console.ResetColor();
                Console.WriteLine($"El servicio tardó demasiado en responder: {timeoutEx.Message}");
                Console.WriteLine("El servicio puede estar sobrecargado o no responder.");
            }
            catch (CommunicationException commEx)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("✗ ERROR DE COMUNICACIÓN");
                Console.ResetColor();
                Console.WriteLine($"No se pudo conectar al servicio WCF: {commEx.Message}");
                Console.WriteLine();
                Console.WriteLine("💡 Soluciones posibles:");
                Console.WriteLine("1. Asegúrate de que el servicio WCF esté ejecutándose");
                Console.WriteLine("2. Ejecuta el proyecto WcfServiceOrders desde Visual Studio (F5)");
                Console.WriteLine("3. Verifica que el puerto esté disponible");
                Console.WriteLine("4. Revisa la configuración del endpoint");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("✗ ERROR INESPERADO");
                Console.ResetColor();
                Console.WriteLine($"Error inesperado: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Error interno: {ex.InnerException.Message}");
                }
                Console.WriteLine($"Tipo de excepción: {ex.GetType().Name}");
            }
        }

        // Método para crear una orden de ejemplo
        private static OrdenMockup CrearOrdenEjemplo()
        {
            var orden = new OrdenMockup
            {
                Cliente = "Juan Pérez",
                EmailCliente = "juan.perez@email.com",
                FechaCreacion = DateTime.Now,
                Estado = "Pendiente"
            };

            // Agregar productos
            orden.Detalles.Add(new DetalleMockup
            {
                ProductoId = 1,
                NombreProducto = "Laptop Dell XPS 13",
                Cantidad = 1,
                PrecioUnitario = 1299.99m
            });

            orden.Detalles.Add(new DetalleMockup
            {
                ProductoId = 2,
                NombreProducto = "Mouse Logitech MX Master",
                Cantidad = 1,
                PrecioUnitario = 89.99m
            });

            orden.Detalles.Add(new DetalleMockup
            {
                ProductoId = 3,
                NombreProducto = "Teclado Mecánico Corsair K95",
                Cantidad = 1,
                PrecioUnitario = 199.99m
            });

            // Calcular total
            orden.MontoTotal = orden.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);

            return orden;
        }

        // Método para mostrar los detalles de la orden
        private static void MostrarDetallesOrden(OrdenMockup orden)
        {
            Console.WriteLine($"Cliente: {orden.Cliente}");
            Console.WriteLine($"Email: {orden.EmailCliente}");
            Console.WriteLine($"Fecha: {orden.FechaCreacion:dd/MM/yyyy HH:mm}");
            Console.WriteLine($"Estado: {orden.Estado}");
            Console.WriteLine();
            Console.WriteLine("Productos:");
            Console.WriteLine("".PadRight(70, '-'));
            
            foreach (var detalle in orden.Detalles)
            {
                Console.WriteLine($"  {detalle.NombreProducto}");
                Console.WriteLine($"    Cantidad: {detalle.Cantidad} | Precio: ${detalle.PrecioUnitario:F2} | Subtotal: ${detalle.Cantidad * detalle.PrecioUnitario:F2}");
            }
            
            Console.WriteLine("".PadRight(70, '-'));
            Console.WriteLine($"TOTAL: ${orden.MontoTotal:F2}");
        }

        // Método para mostrar la respuesta del servicio real
        private static void MostrarRespuestaServicio(RespuestaRegistroOrden respuesta)
        {
            Console.WriteLine();
            Console.WriteLine("=== RESPUESTA DEL SERVICIO WCF ===");
            
            if (respuesta.Exitoso)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✓ ORDEN REGISTRADA EXITOSAMENTE");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine($"📝 Mensaje: {respuesta.Mensaje}");
                Console.WriteLine($"🆔 ID de Orden: {respuesta.OrdenId}");
                Console.WriteLine($"📋 Número de Orden: {respuesta.NumeroOrden}");
                Console.WriteLine($"⏰ Procesado en: {DateTime.Now:HH:mm:ss}");
                
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("🎉 ¡La orden ha sido procesada correctamente por el servicio WCF!");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("✗ ERROR EN EL REGISTRO DE LA ORDEN");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine($"❌ Mensaje de error: {respuesta.Mensaje}");
                
                if (respuesta.OrdenId > 0)
                {
                    Console.WriteLine($"🆔 ID parcial: {respuesta.OrdenId}");
                }
                
                if (!string.IsNullOrEmpty(respuesta.NumeroOrden))
                {
                    Console.WriteLine($"📋 Número de referencia: {respuesta.NumeroOrden}");
                }
                
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("💡 Revisa los datos de la orden e intenta nuevamente.");
                Console.ResetColor();
            }
        }

        // Método para convertir la orden del cliente al formato del servicio usando clases con nombres exactos
        private static Orden ConvertirOrdenAServicio(OrdenMockup ordenCliente)
        {
            var orden = new Orden
            {
                NumeroOrden = $"ORD-{DateTime.Now:yyyyMMddHHmmss}",
                FechaCreacion = DateTime.Now,
                Cliente = ordenCliente.Cliente,
                EmailCliente = ordenCliente.EmailCliente,
                Estado = "Pendiente",
                Detalles = new List<DetalleOrden>()
            };

            foreach (var detalleOriginal in ordenCliente.Detalles)
            {
                var detalle = new DetalleOrden
                {
                    ProductoId = detalleOriginal.ProductoId,
                    NombreProducto = detalleOriginal.NombreProducto,
                    Cantidad = detalleOriginal.Cantidad,
                    PrecioUnitario = detalleOriginal.PrecioUnitario,
                    Subtotal = detalleOriginal.Cantidad * detalleOriginal.PrecioUnitario
                };
                
                orden.Detalles.Add(detalle);
            }

            // Calcular monto total
            orden.MontoTotal = orden.Detalles.Sum(d => d.Subtotal);

            return orden;
        }
    }

    // === DEFINICIONES DEL PROXY DEL SERVICIO WCF ===
    // Estas interfaces y clases representan el contrato del servicio

    /// <summary>
    /// Interfaz que debe coincidir EXACTAMENTE con el contrato del servicio
    /// IMPORTANTE: Mismo nombre y namespace que el servicio
    /// </summary>
    [ServiceContract(Namespace = "http://tempuri.org/")]
    public interface IService1
    {
        [OperationContract]
        string GetData(int value);

        [OperationContract]
        CompositeType GetDataUsingDataContract(CompositeType composite);

        [OperationContract]
        RespuestaRegistroOrden RegistrarOrden(Orden orden);
    }

    /// <summary>
    /// CLASES CON NOMBRES EXACTOS DEL SERVICIO - Esta es la solución real
    /// </summary>
    [DataContract(Namespace = "http://tempuri.org/")]
    public class Orden
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public string NumeroOrden { get; set; }

        [DataMember]
        public DateTime FechaCreacion { get; set; }

        [DataMember]
        public string Cliente { get; set; }

        [DataMember]
        public string EmailCliente { get; set; }

        [DataMember]
        public decimal MontoTotal { get; set; }

        [DataMember]
        public string Estado { get; set; }

        [DataMember]
        public List<DetalleOrden> Detalles { get; set; }

        public Orden()
        {
            Detalles = new List<DetalleOrden>();
            FechaCreacion = DateTime.Now;
            Estado = "Pendiente";
        }
    }

    [DataContract(Namespace = "http://tempuri.org/")]
    public class DetalleOrden
    {
        [DataMember]
        public int ProductoId { get; set; }

        [DataMember]
        public string NombreProducto { get; set; }

        [DataMember]
        public int Cantidad { get; set; }

        [DataMember]
        public decimal PrecioUnitario { get; set; }

        [DataMember]
        public decimal Subtotal { get; set; }
    }

    [DataContract(Namespace = "http://tempuri.org/")]
    public class RespuestaRegistroOrden
    {
        [DataMember]
        public bool Exitoso { get; set; }

        [DataMember]
        public string Mensaje { get; set; }

        [DataMember]
        public int OrdenId { get; set; }

        [DataMember]
        public string NumeroOrden { get; set; }
    }

    [DataContract(Namespace = "http://tempuri.org/")]
    public class CompositeType
    {
        [DataMember]
        public bool BoolValue { get; set; }

        [DataMember]
        public string StringValue { get; set; }
    }

    // === CLASES LOCALES DEL CLIENTE ===
    // Estas clases son para crear las órdenes de ejemplo en el cliente

    public class OrdenMockup
    {
        public int Id { get; set; }
        public string NumeroOrden { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string Cliente { get; set; }
        public string EmailCliente { get; set; }
        public decimal MontoTotal { get; set; }
        public string Estado { get; set; }
        public List<DetalleMockup> Detalles { get; set; }

        public OrdenMockup()
        {
            Detalles = new List<DetalleMockup>();
            FechaCreacion = DateTime.Now;
            Estado = "Pendiente";
        }
    }

    public class DetalleMockup
    {
        public int ProductoId { get; set; }
        public string NombreProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}