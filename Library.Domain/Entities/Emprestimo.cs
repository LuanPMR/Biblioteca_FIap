using Library.Domain.Commons;

namespace Library.Domain.Entities;

public class Emprestimo : BaseEntity
{
    public DateTime DataEmprestimo { get; set; }
    public DateTime? DataDevolucao { get; set; }

    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public int FuncionarioId { get; set; }
    public Funcionario? Funcionario { get; set; }

    public int LivroId { get; set; }
    public Livro? Livro { get; set; }
}

