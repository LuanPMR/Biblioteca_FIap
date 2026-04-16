using Library.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Infrastructure.Configurations;

public class FuncionarioConfiguration : IEntityTypeConfiguration<Funcionario>
{
    public void Configure(EntityTypeBuilder<Funcionario> builder)
    {
        builder.ToTable("Funcionarios");

        builder.HasKey(funcionario => funcionario.Id);

        builder.Property(funcionario => funcionario.Nome)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(funcionario => funcionario.Cargo)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(funcionario => funcionario.Telefone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(funcionario => funcionario.CreatedAt)
            .IsRequired();

        builder.HasMany(funcionario => funcionario.Emprestimos)
            .WithOne(emprestimo => emprestimo.Funcionario)
            .HasForeignKey(emprestimo => emprestimo.FuncionarioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

