using Sellers.Application.Dtos.Sellers;

namespace Sellers.Application.Services.Sellers;

public interface ISellerService
{
    Task<(bool Ok, string? Error, SellerResponse? Data)> CreateAsync(CreateSellerRequest request, CancellationToken ct);
    Task<(bool Ok, string? Error, SellerResponse? Data)> UpdateAsync(Guid id, UpdateSellerRequest request, CancellationToken ct);

    // ✅ Sigue siendo Delete, pero internamente hace soft delete (inactiva)
    Task<(bool Ok, string? Error)> DeleteAsync(Guid id, CancellationToken ct);

    Task<SellerResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<PagedResult<SellerResponse>> GetAllAsync(string? search, int page, int pageSize, CancellationToken ct);
}