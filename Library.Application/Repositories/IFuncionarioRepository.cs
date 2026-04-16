using Library.Domain.Entities;
using Library.Domain.Enums;

namespace Library.Application.Repositories;

public interface IFuncionarioRepository : IRepository<Funcionario>
{
    Task<IReadOnlyList<Funcionario>> GetByCargoAsync(CargoFuncionario cargo, CancellationToken cancellationToken = default);
}

