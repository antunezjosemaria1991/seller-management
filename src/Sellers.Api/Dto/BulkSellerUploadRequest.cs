namespace Sellers.Api.Dto
{
    public class BulkSellerUploadRequest
    {
        public IFormFile File { get; set; } = default!;
    }

}
