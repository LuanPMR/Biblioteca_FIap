using Library.Application.Repositories;
using Library.Domain.Entities;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class AutorRepository : Repository<Autor>, IAutorRepository
{
    public AutorRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Autor?> GetByNomeAsync(string nome, CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(a => a.Nome == nome, cancellationToken);
    }
}

