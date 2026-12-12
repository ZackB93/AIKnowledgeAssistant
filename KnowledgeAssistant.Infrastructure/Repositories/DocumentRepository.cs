using KnowledgeAssistant.Application.DTOs.Documents;
using KnowledgeAssistant.Application.Interfaces.Repositories;
using KnowledgeAssistant.Domain.Entities.Documents;
using KnowledgeAssistant.Infrastructure.Data.Context;
using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;

namespace KnowledgeAssistant.Infrastructure.Repositories
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly KnowledgeContext _context;

        public DocumentRepository(KnowledgeContext context)
        {
            _context = context;
        }

        public async Task<bool> DoesUserOwnChatSessionAsync(int chatSessionId, int userId, CancellationToken ct)
        {
            return await _context.ChatSessions
                .AnyAsync(x => x.Id == chatSessionId && x.UserId == userId, ct);
        }

        public async Task AddDocumentAsync(Document document, CancellationToken ct)
        {
            await _context.Documents.AddAsync(document, ct);
        }

        public async Task<List<DocumentSearchResult>> SearchSimilarChunksAsync(SqlVector<float> queryEmbedding, List<int>? documentIds, int userId, CancellationToken ct)
        {
            var query = _context.DocumentChunks
                .AsNoTracking()
                .Where(x => x.Document.UserId == userId);

            // Restrict the search to selected documents when supplied.
            if (documentIds is { Count: > 0 })
            {
                query = query.Where(x => documentIds.Contains(x.DocumentId));
            }

            // Calculate vector distance inside SQL Server.
            var results = await query
                .Select(x => new
                {
                    Chunk = x,
                    Distance = EF.Functions.VectorDistance(
                        "cosine",
                        x.Embedding,
                        queryEmbedding)
                })
                .OrderBy(x => x.Distance)
                .Take(10)
                .Select(x => new DocumentSearchResult
                {
                    DocumentId = x.Chunk.DocumentId,
                    ChunkId = x.Chunk.Id,
                    FileName = x.Chunk.Document.FileName,
                    ChunkIndex = x.Chunk.ChunkIndex,
                    Content = x.Chunk.Content,

                    // Convert cosine distance into cosine similarity.
                    Similarity = 1 - x.Distance
                })
                .ToListAsync(ct);

            return results;
        }

        public async Task<(List<DocumentResponse> Items, int TotalCount)> GetPaginatedDocumentsAsync(int pageNumber, int pageSize, CancellationToken ct)
        {
            var totalCount = await _context.Documents.CountAsync(ct);

            var items = await _context.Documents
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new DocumentResponse
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    UserName = x.User.FirstName + " " + x.User.LastName,
                    ChatSessionId = x.ChatSessionId,
                    ChatSessionTitle = x.ChatSession != null ? x.ChatSession.Title : null,
                    FileName = x.FileName,
                    ContentType = x.ContentType,
                    SizeBytes = x.SizeBytes,
                    Status = x.Status,
                    ErrorMessage = x.ErrorMessage,
                    ChunkCount = x.Chunks.Count,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task SaveChangesAsync(CancellationToken ct)
        {
            await _context.SaveChangesAsync(ct);
        }
    }
}