namespace Sellers.Application.Dtos.Sellers;

public class CreateSellerRequest
{
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
}