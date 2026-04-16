using Library.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Infrastructure.Configurations;

public class LivroConfiguration : IEntityTypeConfiguration<Livro>
{
    public void Configure(EntityTypeBuilder<Livro> builder)
    {
        builder.ToTable("Livros");

        builder.HasKey(livro => livro.Id);

        builder.Property(livro => livro.Titulo)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(livro => livro.Status)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(livro => livro.DataLocalizacao)
            .IsRequired();

        builder.Property(livro => livro.CreatedAt)
            .IsRequired();

        builder.HasOne(livro => livro.Autor)
            .WithMany(autor => autor.Livros)
            .HasForeignKey(livro => livro.AutorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(livro => livro.Emprestimos)
            .WithOne(emprestimo => emprestimo.Livro)
            .HasForeignKey(emprestimo => emprestimo.LivroId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

