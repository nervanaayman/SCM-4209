
using CreditsService.Models;

namespace CreditsService.Data
{
    public class ResourceStore
    {
        public List<Resource> Resources { get; private set; }
            = new List<Resource>();

        private readonly Dictionary<string, Reservation> reservations = new();

        private readonly object _lock = new();

        private class Reservation
        {
            public string ResourceId { get; set; } = "";
            public int Credits { get; set; }
        }

        public ResourceStore()
        {
            Reset();
        }

        public void Reset()
        {
            lock (_lock)
            {
                Resources = new List<Resource>
                {
                    new Resource
                    {
                        Id = "4209-R1",
                        InitialCapacity = 4229,
                        AvailableCredits = 4229
                    },
                    new Resource
                    {
                        Id = "4209-R2",
                        InitialCapacity = 4234,
                        AvailableCredits = 4234
                    },
                    new Resource
                    {
                        Id = "4209-R3",
                        InitialCapacity = 4239,
                        AvailableCredits = 4239
                    }
                };

                reservations.Clear();
            }
        }

        public bool Reserve(
            string transactionId,
            string resourceId,
            int credits,
            out int availableCredits,
            out string message)
        {
            lock (_lock)
            {
                var resource = Resources.FirstOrDefault(
                    r => r.Id == resourceId);

                availableCredits = resource?.AvailableCredits ?? 0;

                if (resource == null)
                {
                    message = "Resource not found.";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(transactionId))
                {
                    message = "Transaction ID is required.";
                    return false;
                }

                if (credits <= 0)
                {
                    message = "Credits must be positive.";
                    return false;
                }

                if (reservations.ContainsKey(transactionId))
                {
                    message = "Transaction already has a reservation.";
                    return false;
                }

                if (resource.AvailableCredits < credits)
                {
                    message = "Insufficient available credits.";
                    return false;
                }

                resource.AvailableCredits -= credits;

                reservations[transactionId] = new Reservation
                {
                    ResourceId = resourceId,
                    Credits = credits
                };

                availableCredits = resource.AvailableCredits;
                message = "Credits reserved successfully.";
                return true;
            }
        }

        public bool Adjust(
            string transactionId,
            string resourceId,
            int newCredits,
            out int availableCredits,
            out string message)
        {
            lock (_lock)
            {
                var resource = Resources.FirstOrDefault(
                    r => r.Id == resourceId);

                availableCredits = resource?.AvailableCredits ?? 0;

                if (resource == null)
                {
                    message = "Resource not found.";
                    return false;
                }

                if (!reservations.TryGetValue(
                    transactionId, out var reservation))
                {
                    message = "Reservation not found.";
                    return false;
                }

                if (reservation.ResourceId != resourceId)
                {
                    message = "Resource ID does not match the reservation.";
                    return false;
                }

                if (newCredits <= 0)
                {
                    message = "Credits must be positive.";
                    return false;
                }

                int newAvailable =
                    resource.AvailableCredits
                    + reservation.Credits
                    - newCredits;

                if (newAvailable < 0)
                {
                    message = "Insufficient available credits.";
                    return false;
                }

                if (newAvailable > resource.InitialCapacity)
                {
                    message = "Invalid adjusted capacity.";
                    return false;
                }

                resource.AvailableCredits = newAvailable;
                reservation.Credits = newCredits;

                availableCredits = resource.AvailableCredits;
                message = "Reservation adjusted successfully.";
                return true;
            }
        }

        public bool Release(
            string transactionId,
            string resourceId,
            out int availableCredits,
            out string message)
        {
            lock (_lock)
            {
                var resource = Resources.FirstOrDefault(
                    r => r.Id == resourceId);

                availableCredits = resource?.AvailableCredits ?? 0;

                if (resource == null)
                {
                    message = "Resource not found.";
                    return false;
                }

                if (!reservations.TryGetValue(
                    transactionId, out var reservation))
                {
                    message = "Reservation not found or already released.";
                    return false;
                }

                if (reservation.ResourceId != resourceId)
                {
                    message = "Resource ID does not match the reservation.";
                    return false;
                }

                resource.AvailableCredits += reservation.Credits;

                reservations.Remove(transactionId);

                availableCredits = resource.AvailableCredits;
                message = "Credits released successfully.";
                return true;
            }
        }

        public bool GetAvailability(
            string resourceId,
            out int availableCredits)
        {
            lock (_lock)
            {
                var resource = Resources.FirstOrDefault(
                    r => r.Id == resourceId);

                availableCredits = resource?.AvailableCredits ?? 0;

                return resource != null;
            }
        }
    }
}
