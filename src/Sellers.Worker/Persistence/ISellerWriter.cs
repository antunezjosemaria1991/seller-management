namespace Sellers.Worker.Persistence;

public interface ISellerWriter
{
    Task<bool> CreateIfNotExistsAsync(string name, string email);
}