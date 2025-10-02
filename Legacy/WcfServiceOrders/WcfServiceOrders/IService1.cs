using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace WcfServiceOrders
{
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de interfaz "IService1" en el código y en el archivo de configuración a la vez.
    [ServiceContract(Namespace = "http://tempuri.org/")]
    public interface IService1
    {

        [OperationContract]
        string GetData(int value);

        [OperationContract]
        CompositeType GetDataUsingDataContract(CompositeType composite);

        // Operación para registrar una nueva orden de compra
        [OperationContract]
        RespuestaRegistroOrden RegistrarOrden(Orden orden);

        // TODO: agregue aquí sus operaciones de servicio
    }


    // Utilice un contrato de datos, como se ilustra en el ejemplo siguiente, para agregar tipos compuestos a las operaciones de servicio.
    [DataContract(Namespace = "http://tempuri.org/")]
    public class CompositeType
    {
        bool boolValue = true;
        string stringValue = "Hello ";

        [DataMember]
        public bool BoolValue
        {
            get { return boolValue; }
            set { boolValue = value; }
        }

        [DataMember]
        public string StringValue
        {
            get { return stringValue; }
            set { stringValue = value; }
        }
    }

    // Modelo de datos para la Orden de Compra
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

    // Modelo de datos para el detalle de la orden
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

    // Respuesta del servicio para el registro de orden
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
}
