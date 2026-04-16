using Library.Domain.Entities;
using Library.Domain.Enums;

namespace Library.Application.Repositories;

public interface ILivroRepository : IRepository<Livro>
{
    Task<IReadOnlyList<Livro>> GetByStatusAsync(StatusLivro status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Livro>> GetByAutorIdAsync(int autorId, CancellationToken cancellationToken = default);
}

