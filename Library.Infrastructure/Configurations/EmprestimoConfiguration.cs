using Library.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Infrastructure.Configurations;

public class EmprestimoConfiguration : IEntityTypeConfiguration<Emprestimo>
{
    public void Configure(EntityTypeBuilder<Emprestimo> builder)
    {
        builder.ToTable("Emprestimos");

        builder.HasKey(emprestimo => emprestimo.Id);

        builder.Property(emprestimo => emprestimo.DataEmprestimo)
            .IsRequired();

        builder.Property(emprestimo => emprestimo.DataDevolucao)
            .IsRequired(false);

        builder.Property(emprestimo => emprestimo.CreatedAt)
            .IsRequired();

        builder.HasOne(emprestimo => emprestimo.Cliente)
            .WithMany(cliente => cliente.Emprestimos)
            .HasForeignKey(emprestimo => emprestimo.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(emprestimo => emprestimo.Funcionario)
            .WithMany(funcionario => funcionario.Emprestimos)
            .HasForeignKey(emprestimo => emprestimo.FuncionarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(emprestimo => emprestimo.Livro)
            .WithMany(livro => livro.Emprestimos)
            .HasForeignKey(emprestimo => emprestimo.LivroId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

