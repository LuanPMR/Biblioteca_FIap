using Library.Application.Repositories;
using Library.Domain.Entities;
using Library.Domain.Enums;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class LivroRepository : Repository<Livro>, ILivroRepository
{
    public LivroRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Livro>> GetByStatusAsync(StatusLivro status, CancellationToken cancellationToken = default)
    {
        return await DbSet.Where(l => l.Status == status).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Livro>> GetByAutorIdAsync(int autorId, CancellationToken cancellationToken = default)
    {
        return await DbSet.Where(l => l.AutorId == autorId).ToListAsync(cancellationToken);
    }
}

