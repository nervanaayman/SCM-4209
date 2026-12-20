
using Grpc.Core;
using CreditsService;
using CreditsService.Data;

namespace CreditsService.Services
{
    public class CreditsGrpcService : Credits.CreditsBase
    {
        private readonly ResourceStore _store;

        public CreditsGrpcService(ResourceStore store)
        {
            _store = store;
        }

        public override Task<CreditsResponse> Reserve(
            ReserveRequest request,
            ServerCallContext context)
        {
            bool success = _store.Reserve(
                request.TransactionId,
                request.ResourceId,
                request.Credits,
                out int available,
                out string message
            );

            return Task.FromResult(new CreditsResponse
            {
                Success = success,
                Message = message,
                AvailableCredits = available
            });
        }

        public override Task<CreditsResponse> Adjust(
            AdjustRequest request,
            ServerCallContext context)
        {
            bool success = _store.Adjust(
                request.TransactionId,
                request.ResourceId,
                request.NewCredits,
                out int available,
                out string message
            );

            return Task.FromResult(new CreditsResponse
            {
                Success = success,
                Message = message,
                AvailableCredits = available
            });
        }

        public override Task<CreditsResponse> Release(
            ReleaseRequest request,
            ServerCallContext context)
        {
            bool success = _store.Release(
                request.TransactionId,
                request.ResourceId,
                out int available,
                out string message
            );

            return Task.FromResult(new CreditsResponse
            {
                Success = success,
                Message = message,
                AvailableCredits = available
            });
        }

        public override Task<AvailabilityResponse> GetAvailability(
            AvailabilityRequest request,
            ServerCallContext context)
        {
            bool found = _store.GetAvailability(
                request.ResourceId,
                out int available
            );

            return Task.FromResult(new AvailabilityResponse
            {
                Success = found,
                Message = found
                    ? "Resource found."
                    : "Resource not found.",
                AvailableCredits = available
            });
        }
    }
}
