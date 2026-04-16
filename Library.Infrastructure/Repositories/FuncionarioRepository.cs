using Library.Application.Repositories;
using Library.Domain.Entities;
using Library.Domain.Enums;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class FuncionarioRepository : Repository<Funcionario>, IFuncionarioRepository
{
    public FuncionarioRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Funcionario>> GetByCargoAsync(CargoFuncionario cargo, CancellationToken cancellationToken = default)
    {
        return await DbSet.Where(f => f.Cargo == cargo).ToListAsync(cancellationToken);
    }
}

