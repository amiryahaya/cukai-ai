using CukaiAI.SharedKernel.Entities;
using CukaiAI.SharedKernel.Interfaces;
using CukaiAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CukaiAI.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly CukaiDbContext _context;

    public UserRepository(CukaiDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Users
            .Include(u => u.TaxProfile)
            .Include(u => u.Subscription)
            .FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        return await _context.Users
            .Include(u => u.TaxProfile)
            .Include(u => u.Subscription)
            .FirstOrDefaultAsync(u => u.Email == email, ct);
    }

    public async Task<bool> ExistsAsync(string email, CancellationToken ct = default)
    {
        return await _context.Users
            .AnyAsync(u => u.Email == email, ct);
    }

    public async Task<User> CreateAsync(User user, CancellationToken ct = default)
    {
        user.CreatedAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;

        _context.Users.Add(user);
        await _context.SaveChangesAsync(ct);

        return user;
    }

    public async Task UpdateAsync(User user, CancellationToken ct = default)
    {
        user.UpdatedAt = DateTime.UtcNow;

        _context.Users.Update(user);
        await _context.SaveChangesAsync(ct);
    }
}
