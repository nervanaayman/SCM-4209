
namespace RentalService.Services
{
    public class RentalValidator
    {
        public static bool IsValid(int quantity, int days)
        {
            if (quantity <= 0)
            {
                return false;
            }

            if (days < 1 || days > 4)
            {
                return false;
            }

            return true;
        }

        public static bool IsValidResourceId(string resourceId)
        {
            string[] validResources =
            {
                "4209-R1",
                "4209-R2",
                "4209-R3"
            };

            return validResources.Contains(resourceId);
        }

        public static int CalculateCredits(int quantity, int days)
        {
            if (!IsValid(quantity, days))
            {
                throw new ArgumentException(
                    "Invalid rental quantity or days."
                );
            }

            return checked(quantity * days);
        }
    }
}
