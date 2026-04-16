using Library.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Infrastructure.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");

        builder.HasKey(cliente => cliente.Id);

        builder.Property(cliente => cliente.Nome)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(cliente => cliente.CPF)
            .IsRequired()
            .HasMaxLength(14);

        builder.Property(cliente => cliente.Telefone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(cliente => cliente.Email)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(cliente => cliente.CreatedAt)
            .IsRequired();

        builder.HasIndex(cliente => cliente.CPF)
            .IsUnique();

        builder.HasIndex(cliente => cliente.Email)
            .IsUnique();

        builder.HasMany(cliente => cliente.Emprestimos)
            .WithOne(emprestimo => emprestimo.Cliente)
            .HasForeignKey(emprestimo => emprestimo.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

