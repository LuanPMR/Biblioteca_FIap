using Library.Domain.Entities;

namespace Library.Application.Repositories;

public interface IEmprestimoRepository : IRepository<Emprestimo>
{
    Task<IReadOnlyList<Emprestimo>> GetByClienteIdAsync(int clienteId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Emprestimo>> GetByLivroIdAsync(int livroId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Emprestimo>> GetEmprestimosAtivosAsync(CancellationToken cancellationToken = default);
}

