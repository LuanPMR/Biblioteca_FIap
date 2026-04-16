using Library.Application.Repositories;
using Library.Domain.Entities;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class EmprestimoRepository : Repository<Emprestimo>, IEmprestimoRepository
{
    public EmprestimoRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Emprestimo>> GetByClienteIdAsync(int clienteId, CancellationToken cancellationToken = default)
    {
        return await DbSet.Where(e => e.ClienteId == clienteId).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Emprestimo>> GetByLivroIdAsync(int livroId, CancellationToken cancellationToken = default)
    {
        return await DbSet.Where(e => e.LivroId == livroId).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Emprestimo>> GetEmprestimosAtivosAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet.Where(e => e.DataDevolucao == null).ToListAsync(cancellationToken);
    }
}

