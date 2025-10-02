using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace WcfServiceOrders
{
    // Servicio de Órdenes de Compra - Renamed from Service1 to svrOrden
    public class svrOrden : IService1
    {
        public string GetData(int value)
        {
            return string.Format("You entered: {0}", value);
        }

        public CompositeType GetDataUsingDataContract(CompositeType composite)
        {
            if (composite == null)
            {
                throw new ArgumentNullException("composite");
            }
            if (composite.BoolValue)
            {
                composite.StringValue += "Suffix";
            }
            return composite;
        }

        // Implementación del método RegistrarOrden - simula el registro en base de datos
        public RespuestaRegistroOrden RegistrarOrden(Orden orden)
        {
            try
            {
                // Log de depuración
                System.Diagnostics.Debug.WriteLine($"[DEBUG] RegistrarOrden llamado - Cliente: {orden?.Cliente}");
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Detalles recibidos: {orden?.Detalles?.Count ?? 0}");
                
                // Validaciones básicas
                if (orden == null)
                {
                    System.Diagnostics.Debug.WriteLine("[DEBUG] Error: Orden es nula");
                    return new RespuestaRegistroOrden
                    {
                        Exitoso = false,
                        Mensaje = "La orden no puede ser nula",
                        OrdenId = 0,
                        NumeroOrden = ""
                    };
                }

                if (string.IsNullOrEmpty(orden.Cliente))
                {
                    System.Diagnostics.Debug.WriteLine("[DEBUG] Error: Cliente es nulo o vacío");
                    return new RespuestaRegistroOrden
                    {
                        Exitoso = false,
                        Mensaje = "El cliente es requerido",
                        OrdenId = 0,
                        NumeroOrden = ""
                    };
                }

                if (orden.Detalles == null || orden.Detalles.Count == 0)
                {
                    System.Diagnostics.Debug.WriteLine($"[DEBUG] Error: Detalles nulos o vacíos - Count: {orden.Detalles?.Count ?? -1}");
                    return new RespuestaRegistroOrden
                    {
                        Exitoso = false,
                        Mensaje = "La orden debe tener al menos un detalle",
                        OrdenId = 0,
                        NumeroOrden = ""
                    };
                }

                // Simulación de lógica de negocio
                // En un escenario real, aquí se haría la inserción en la base de datos
                
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Validaciones pasadas. Procesando orden...");
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Cliente: {orden.Cliente}");
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Total de detalles: {orden.Detalles.Count}");
                
                foreach (var detalle in orden.Detalles)
                {
                    System.Diagnostics.Debug.WriteLine($"[DEBUG] Detalle: {detalle.NombreProducto} - Qty: {detalle.Cantidad} - Precio: {detalle.PrecioUnitario}");
                }
                
                // Generar ID simulado
                Random random = new Random();
                int nuevoId = random.Next(1000, 9999);
                
                // Generar número de orden
                string numeroOrden = $"ORD-{DateTime.Now:yyyyMMdd}-{nuevoId}";
                
                // Calcular monto total si no viene calculado
                if (orden.MontoTotal <= 0)
                {
                    decimal total = 0;
                    foreach (var detalle in orden.Detalles)
                    {
                        detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
                        total += detalle.Subtotal;
                    }
                    orden.MontoTotal = total;
                }

                // Simular persistencia en BD
                System.Threading.Thread.Sleep(100); // Simula tiempo de procesamiento

                // Log simulado de la operación
                string logMessage = $"[{DateTime.Now}] Orden registrada - Cliente: {orden.Cliente}, Total: ${orden.MontoTotal:F2}, Productos: {orden.Detalles.Count}";
                System.Diagnostics.Debug.WriteLine(logMessage);

                // Respuesta exitosa
                return new RespuestaRegistroOrden
                {
                    Exitoso = true,
                    Mensaje = "Orden registrada exitosamente",
                    OrdenId = nuevoId,
                    NumeroOrden = numeroOrden
                };
            }
            catch (Exception ex)
            {
                // Manejo de errores
                string errorMessage = $"Error interno del servidor: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"[ERROR] {DateTime.Now} - {errorMessage}");
                
                return new RespuestaRegistroOrden
                {
                    Exitoso = false,
                    Mensaje = errorMessage,
                    OrdenId = 0,
                    NumeroOrden = ""
                };
            }
        }
    }
}