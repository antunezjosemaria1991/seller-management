using Microsoft.EntityFrameworkCore;
using Sellers.Application.Dtos.Sellers;
using Sellers.Domain.Entities;
using Sellers.Infrastructure.Persistence;

namespace Sellers.Application.Services.Sellers;

public class SellerService : ISellerService
{
    private readonly AppDbContext _db;

    public SellerService(AppDbContext db) => _db = db;

    public async Task<(bool Ok, string? Error, SellerResponse? Data)> CreateAsync(CreateSellerRequest request, CancellationToken ct)
    {
        var name = request.Name?.Trim();
        var email = request.Email?.Trim();

        if (string.IsNullOrWhiteSpace(name))
            return (false, "Name is required.", null);

        if (string.IsNullOrWhiteSpace(email))
            return (false, "Email is required.", null);

        if (!email.Contains("@") || !email.Contains("."))
            return (false, "Email is invalid.", null);

        email = email.ToLowerInvariant();

        // ✅ con QueryFilter activo, esto NO ve borrados lógicos
        var exists = await _db.Sellers.AnyAsync(x => x.Email.ToLower() == email, ct);
        if (exists)
            return (false, "Email already exists.", null);

        var seller = new Seller(name, email);

        _db.Sellers.Add(seller);
        await _db.SaveChangesAsync(ct);

        return (true, null, Map(seller));
    }

    public async Task<SellerResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        // ✅ con QueryFilter activo, no devuelve borrados lógicos
        return await _db.Sellers
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new SellerResponse
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                CreatedAt = x.CreatedAt
            })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<PagedResult<SellerResponse>> GetAllAsync(string? search, int page, int pageSize, CancellationToken ct)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        // ✅ con QueryFilter activo, lista solo no-borrados
        var query = _db.Sellers.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim().ToLowerInvariant();
            query = query.Where(x =>
                x.Name.ToLower().Contains(search) ||
                x.Email.ToLower().Contains(search));
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new SellerResponse
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync(ct);

        return new PagedResult<SellerResponse>
        {
            Page = page,
            PageSize = pageSize,
            Total = total,
            Items = items
        };
    }

    public async Task<(bool Ok, string? Error, SellerResponse? Data)> UpdateAsync(Guid id, UpdateSellerRequest request, CancellationToken ct)
    {
        // ✅ con QueryFilter activo, no te deja editar borrados
        var seller = await _db.Sellers.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (seller is null)
            return (false, "Seller not found.", null);

        var name = request.Name?.Trim();
        var email = request.Email?.Trim();

        if (string.IsNullOrWhiteSpace(name))
            return (false, "Name is required.", null);

        if (string.IsNullOrWhiteSpace(email))
            return (false, "Email is required.", null);

        if (!email.Contains("@") || !email.Contains("."))
            return (false, "Email is invalid.", null);

        email = email.ToLowerInvariant();

        // ✅ email único (solo entre activos)
        var emailInUse = await _db.Sellers.AnyAsync(x => x.Id != id && x.Email.ToLower() == email, ct);
        if (emailInUse)
            return (false, "Email already exists.", null);

        seller.SetName(name);
        seller.SetEmail(email);

        await _db.SaveChangesAsync(ct);

        return (true, null, Map(seller));
    }

    public async Task<(bool Ok, string? Error)> DeleteAsync(Guid id, CancellationToken ct)
    {
        // ✅ con QueryFilter activo, solo borra lógicamente activos
        var seller = await _db.Sellers.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (seller is null)
            return (false, "Seller not found.");

        // ✅ soft delete
        seller.Delete();

        await _db.SaveChangesAsync(ct);

        return (true, null);
    }

    private static SellerResponse Map(Seller s) => new()
    {
        Id = s.Id,
        Name = s.Name,
        Email = s.Email,
        CreatedAt = s.CreatedAt
    };
}
