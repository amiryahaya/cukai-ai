using CukaiAI.SharedKernel.Entities;

namespace CukaiAI.SharedKernel.Interfaces;

public interface IDocumentRepository
{
    Task<Document> CreateAsync(Document document, CancellationToken ct = default);
    Task<Document?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Document>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task UpdateAsync(Document document, CancellationToken ct = default);
}
