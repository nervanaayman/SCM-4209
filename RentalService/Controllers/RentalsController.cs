
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalService.Models;
using RentalService.Services;
using RentalService.Data;
using CreditsService;

namespace RentalService.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/rentals")]
    public class RentalsController : ControllerBase
    {
        private readonly TransactionStore _store;
        private readonly Credits.CreditsClient _creditsClient;
        private readonly RentalService.WebSockets.WebSocketManager _webSocketManager;

        public RentalsController(
            TransactionStore store,
            Credits.CreditsClient creditsClient,
            RentalService.WebSockets.WebSocketManager webSocketManager)
        {
            _store = store;
            _creditsClient = creditsClient;
            _webSocketManager = webSocketManager;
        }

        [HttpGet("health")]
        public IActionResult Health()
        {
            return Ok(new
            {
                Service = "RentalService",
                Status = "Running"
            });
        }

        [HttpPost("validate")]
        public IActionResult Validate([FromBody] RentalRequest request)
        {
            if (!RentalValidator.IsValidResourceId(request.ResourceId))
                return BadRequest("Invalid Resource ID.");

            if (!RentalValidator.IsValid(request.Quantity, request.Days))
                return BadRequest("Quantity must be positive and days must be 1 to 4.");

            try
            {
                int credits = RentalValidator.CalculateCredits(
                    request.Quantity, request.Days);

                return Ok(new
                {
                    request.ResourceId,
                    request.Quantity,
                    request.Days,
                    TotalCredits = credits
                });
            }
            catch (OverflowException)
            {
                return BadRequest("Credits value is too large.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RentalRequest request)
        {
            if (!RentalValidator.IsValidResourceId(request.ResourceId))
                return BadRequest("Invalid Resource ID.");

            if (!RentalValidator.IsValid(request.Quantity, request.Days))
                return BadRequest("Quantity must be positive and days must be 1 to 4.");

            int credits;

            try
            {
                credits = RentalValidator.CalculateCredits(
                    request.Quantity, request.Days);
            }
            catch (OverflowException)
            {
                return BadRequest("Credits value is too large.");
            }

            string transactionId = Guid.NewGuid().ToString("N");

            try
            {
                var response = _creditsClient.Reserve(
                    new ReserveRequest
                    {
                        TransactionId = transactionId,
                        ResourceId = request.ResourceId,
                        Credits = credits
                    });

                if (!response.Success)
                    return BadRequest(response.Message);

                var rental = new Rental
                {
                    TransactionId = transactionId,
                    ResourceId = request.ResourceId,
                    Quantity = request.Quantity,
                    Days = request.Days,
                    TotalCredits = credits,
                    IsActive = true
                };

                _store.Add(rental);

                await _webSocketManager.NotifyAsync(
                    transactionId,
                    request.ResourceId,
                    "created",
                    response.AvailableCredits);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = rental.Id },
                    rental);
            }
            catch (Grpc.Core.RpcException)
            {
                return StatusCode(503, "CreditsService is unavailable.");
            }
        }

        // Get all rentals
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_store.GetAll());
        }

        // Get rental by ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var rental = _store.GetById(id);

            if (rental == null)
                return NotFound("Rental not found.");

            return Ok(rental);
        }

        // Update rental - Admin only
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] RentalRequest request)
        {
            var existing = _store.GetById(id);

            if (existing == null)
                return NotFound("Rental not found.");

            if (request.ResourceId != existing.ResourceId)
                return BadRequest("Changing Resource ID is not supported.");

            if (!RentalValidator.IsValid(request.Quantity, request.Days))
                return BadRequest("Quantity must be positive and days must be 1 to 4.");

            int credits;

            try
            {
                credits = RentalValidator.CalculateCredits(
                    request.Quantity, request.Days);
            }
            catch (OverflowException)
            {
                return BadRequest("Credits value is too large.");
            }

            try
            {
                var response = _creditsClient.Adjust(
                    new AdjustRequest
                    {
                        TransactionId = existing.TransactionId,
                        ResourceId = existing.ResourceId,
                        NewCredits = credits
                    });

                if (!response.Success)
                    return BadRequest(response.Message);

                var updatedRental = new Rental
                {
                    TransactionId = existing.TransactionId,
                    ResourceId = existing.ResourceId,
                    Quantity = request.Quantity,
                    Days = request.Days,
                    TotalCredits = credits,
                    IsActive = true
                };

                _store.Update(id, updatedRental);

                await _webSocketManager.NotifyAsync(
                    existing.TransactionId,
                    existing.ResourceId,
                    "updated",
                    response.AvailableCredits);

                return Ok(_store.GetById(id));
            }
            catch (Grpc.Core.RpcException)
            {
                return StatusCode(503, "CreditsService is unavailable.");
            }
        }

        // Delete rental - Admin only
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var rental = _store.GetById(id);

            if (rental == null)
                return NotFound("Rental not found.");

            try
            {
                var response = _creditsClient.Release(
                    new ReleaseRequest
                    {
                        TransactionId = rental.TransactionId,
                        ResourceId = rental.ResourceId
                    });

                if (!response.Success)
                    return BadRequest(response.Message);

                _store.Delete(id);

                await _webSocketManager.NotifyAsync(
                    rental.TransactionId,
                    rental.ResourceId,
                    "cancelled",
                    response.AvailableCredits);

                return Ok("Rental deleted and credits released successfully.");
            }
            catch (Grpc.Core.RpcException)
            {
                return StatusCode(503, "CreditsService is unavailable.");
            }
        }
    }
}
