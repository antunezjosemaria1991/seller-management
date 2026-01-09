namespace Sellers.Application.Contracts;

public sealed class BulkSellerMessage
{
    public Guid JobId { get; set; }
    public int RowNumber { get; set; }   // para reportar errores
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
}