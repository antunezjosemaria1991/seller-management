using Microsoft.EntityFrameworkCore;
using Sellers.Domain.Entities;
using Sellers.Infrastructure.Persistence;
using Sellers.Worker.Persistence;

public sealed class SellerWriter : ISellerWriter
{
    private readonly AppDbContext _db;

    public SellerWriter(AppDbContext db)
    {
        _db = db;
    }

    public async Task<bool> CreateIfNotExistsAsync(string name, string email)
    {
        var exists = await _db.Sellers.AnyAsync(x => x.Email == email);
        if (exists) return false;

        // OJO: acá tenés que crear Seller con el constructor real de tu dominio
        // Si tu Seller no admite inicializador con { }, usá su constructor/factory.
        _db.Sellers.Add(new Seller(name, email)); // <-- ajusta si tu entidad es distinta
        await _db.SaveChangesAsync();
        return true;
    }
}