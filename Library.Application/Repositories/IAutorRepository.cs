using Library.Domain.Entities;

namespace Library.Application.Repositories;

public interface IAutorRepository : IRepository<Autor>
{
    Task<Autor?> GetByNomeAsync(string nome, CancellationToken cancellationToken = default);
}

