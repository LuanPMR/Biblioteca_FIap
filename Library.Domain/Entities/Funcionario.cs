using Library.Domain.Commons;
using Library.Domain.Enums;

namespace Library.Domain.Entities;

public class Funcionario : BaseEntity
{
    public string Nome { get; set; } = string.Empty;
    public CargoFuncionario Cargo { get; set; }
    public string Telefone { get; set; } = string.Empty;

    public ICollection<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();
}

