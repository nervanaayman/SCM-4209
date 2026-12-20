namespace RentalService.Models
{
    public class Rental
    {
        public int Id { get; set; }

        public string TransactionId { get; set; } = "";

        public string ResourceId { get; set; } = "";

        public int Quantity { get; set; }

        public int Days { get; set; }

        public int TotalCredits { get; set; }

        public bool IsActive { get; set; }
        
    }
}