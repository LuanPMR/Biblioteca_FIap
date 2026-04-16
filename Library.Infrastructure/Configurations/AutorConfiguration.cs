using Library.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Infrastructure.Configurations;

public class AutorConfiguration : IEntityTypeConfiguration<Autor>
{
    public void Configure(EntityTypeBuilder<Autor> builder)
    {
        builder.ToTable("Autores");

        builder.HasKey(autor => autor.Id);

        builder.Property(autor => autor.Nome)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(autor => autor.CreatedAt)
            .IsRequired();

        builder.HasMany(autor => autor.Livros)
            .WithOne(livro => livro.Autor)
            .HasForeignKey(livro => livro.AutorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

