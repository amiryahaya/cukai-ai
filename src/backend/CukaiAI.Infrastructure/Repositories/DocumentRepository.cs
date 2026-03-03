using CukaiAI.SharedKernel.Entities;
using CukaiAI.SharedKernel.Interfaces;
using CukaiAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CukaiAI.Infrastructure.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly CukaiDbContext _context;

    public DocumentRepository(CukaiDbContext context)
    {
        _context = context;
    }

    public async Task<Document> CreateAsync(Document document, CancellationToken ct = default)
    {
        document.CreatedAt = DateTime.UtcNow;
        document.UpdatedAt = DateTime.UtcNow;

        _context.Documents.Add(document);
        await _context.SaveChangesAsync(ct);

        return document;
    }

    public async Task<Document?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Documents
            .FirstOrDefaultAsync(d => d.Id == id, ct);
    }

    public async Task<List<Document>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        return await _context.Documents
            .Where(d => d.UserId == userId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task UpdateAsync(Document document, CancellationToken ct = default)
    {
        document.UpdatedAt = DateTime.UtcNow;

        _context.Documents.Update(document);
        await _context.SaveChangesAsync(ct);
    }
}
