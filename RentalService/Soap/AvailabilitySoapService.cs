using System.ServiceModel;
using CreditsService;

namespace RentalService.Soap
{
    public class AvailabilitySoapService
        : IAvailabilitySoapService
    {
        private readonly Credits.CreditsClient _creditsClient;

        public AvailabilitySoapService(
            Credits.CreditsClient creditsClient)
        {
            _creditsClient = creditsClient;
        }

        public AvailabilitySoapResponse GetAvailability(
            string resourceId)
        {
            try
            {
                var result = _creditsClient.GetAvailability(
                    new AvailabilityRequest
                    {
                        ResourceId = resourceId
                    });

                if (!result.Success)
                {
                    throw new FaultException(
                        "Invalid Resource ID.");
                }

                return new AvailabilitySoapResponse
                {
                    ResourceId = resourceId,
                    Success = true,
                    Message = result.Message,
                    AvailableCredits = result.AvailableCredits
                };
            }
           catch (Grpc.Core.RpcException ex)
{
    Console.WriteLine("gRPC ERROR:");
    Console.WriteLine(ex.ToString());

    throw new FaultException(
        "CreditsService is unavailable.");
}
        }
    }
}