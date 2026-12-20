
using Grpc.Net.Client;
using CreditsService;

var channel = GrpcChannel.ForAddress("http://localhost:5103");

var client = new Credits.CreditsClient(channel);

Console.Write("Enter Transaction ID: ");
string transactionId = Console.ReadLine() ?? "";

Console.Write("Enter Resource ID: ");
string resourceId = Console.ReadLine() ?? "";

Console.WriteLine("\nFirst Release:");

var first = client.Release(new ReleaseRequest
{
    TransactionId = transactionId,
    ResourceId = resourceId
});

Console.WriteLine($"Success: {first.Success}");
Console.WriteLine($"Message: {first.Message}");
Console.WriteLine($"Available Credits: {first.AvailableCredits}");

Console.WriteLine("\nSecond Release:");

var second = client.Release(new ReleaseRequest
{
    TransactionId = transactionId,
    ResourceId = resourceId
});

Console.WriteLine($"Success: {second.Success}");
Console.WriteLine($"Message: {second.Message}");
Console.WriteLine($"Available Credits: {second.AvailableCredits}");

await channel.ShutdownAsync();
