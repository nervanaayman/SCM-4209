namespace RentalService.Models
{
    public class RentalRequest
    {
        public string ResourceId { get; set; } = "";

        public int Quantity { get; set; }

        public int Days { get; set; }
    }
}