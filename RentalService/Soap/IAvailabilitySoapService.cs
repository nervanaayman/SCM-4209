using System.ServiceModel;
using System.Xml.Serialization;

namespace RentalService.Soap
{
    [ServiceContract(
        Namespace = "http://scm4209.com/soap")]
    [XmlSerializerFormat]
    public interface IAvailabilitySoapService
    {
        [OperationContract]
        AvailabilitySoapResponse GetAvailability(
            string resourceId);
    }

    [XmlType(Namespace = "http://scm4209.com/soap")]
    public class AvailabilitySoapResponse
    {
        public string ResourceId { get; set; } = "";

        public bool Success { get; set; }

        public string Message { get; set; } = "";

        public int AvailableCredits { get; set; }
    }
}