using Library.Domain.Commons;
using Library.Domain.Enums;

namespace Library.Domain.Entities;

public class Livro : BaseEntity
{
    public string Titulo { get; set; } = string.Empty;
    public StatusLivro Status { get; set; }
    public DateTime DataLocalizacao { get; set; }

    public int AutorId { get; set; }
    public Autor? Autor { get; set; }

    public ICollection<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();
}

