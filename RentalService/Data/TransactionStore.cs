
using RentalService.Models;

namespace RentalService.Data
{
    public class TransactionStore
    {
        private static readonly List<Rental> rentals = new();

        private static int nextId = 1;

        public List<Rental> GetAll()
        {
            return rentals;
        }

        public Rental? GetById(int id)
        {
            return rentals.FirstOrDefault(r => r.Id == id);
        }

        public Rental Add(Rental rental)
        {
            rental.Id = nextId++;

            rentals.Add(rental);

            return rental;
        }

        public bool Update(int id, Rental updatedRental)
        {
            var rental = GetById(id);

            if (rental == null)
                return false;

            rental.ResourceId = updatedRental.ResourceId;
            rental.Quantity = updatedRental.Quantity;
            rental.Days = updatedRental.Days;
            rental.TotalCredits = updatedRental.TotalCredits;

            return true;
        }

        public bool Delete(int id)
        {
            var rental = GetById(id);

            if (rental == null)
                return false;

            rentals.Remove(rental);

            return true;
        }
    }
}
