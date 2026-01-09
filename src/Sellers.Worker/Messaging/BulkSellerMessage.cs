namespace Sellers.Worker.Messaging;

public sealed class BulkSellerMessage
{
    public Guid JobId { get; set; }
    public int RowNumber { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
}