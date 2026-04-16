using Library.Domain.Commons;

namespace Library.Domain.Entities;

public class Autor : BaseEntity
{
    public string Nome { get; set; } = string.Empty;

    public ICollection<Livro> Livros { get; set; } = new List<Livro>();
}

