using Library.Domain.Commons;

namespace Library.Domain.Entities;

public class Cliente : BaseEntity
{
    public string Nome { get; set; } = string.Empty;
    public string CPF { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public ICollection<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();
}

