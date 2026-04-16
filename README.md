# Library Fiap

## Informacoes do Projeto

**Instituicao:** FIAP
**Data:** Abril de 2026
**Versao:** 2.0

## Autores

- Mathaus Victor Souza Marcelino (RM564146)
- Luan Peixoto Marins Rocha (RM562258)
- Vinicius Luis Exposito Morassi Garcia (RM563340)

## Descricao

API Web para gerenciamento de biblioteca desenvolvida com .NET 10.0 e Entity Framework Core 9.0.
Implementa Clean Architecture com separacao rigorosa de responsabilidades entre camadas.

## Tecnologias

- Framework: .NET 10.0
- ORM: Entity Framework Core 9.0
- Database: SQLite
- Arquitetura: Clean Architecture
- Padrao: Repository Pattern com Injecao de Dependencia

## Estrutura do Projeto

```
Library-Fiap/
├── Library.Domain/
│   ├── Commons/
│   │   └── BaseEntity.cs
│   ├── Entities/
│   │   ├── Autor.cs
│   │   ├── Livro.cs
│   │   ├── Cliente.cs
│   │   ├── Funcionario.cs
│   │   └── Emprestimo.cs
│   └── Enums/
│       ├── StatusLivro.cs
│       └── CargoFuncionario.cs
│
├── Library.Application/
│   └── Repositories/
│       ├── IRepository.cs
│       ├── IAutorRepository.cs
│       ├── ILivroRepository.cs
│       ├── IClienteRepository.cs
│       ├── IFuncionarioRepository.cs
│       └── IEmprestimoRepository.cs
│
├── Library.Infrastructure/
│   ├── Persistence/
│   │   ├── AppDbContext.cs
│   │   └── AppDbContextFactory.cs
│   ├── Configurations/
│   │   ├── AutorConfiguration.cs
│   │   ├── LivroConfiguration.cs
│   │   ├── ClienteConfiguration.cs
│   │   ├── FuncionarioConfiguration.cs
│   │   └── EmprestimoConfiguration.cs
│   ├── Repositories/
│   │   ├── Repository.cs
│   │   ├── AutorRepository.cs
│   │   ├── LivroRepository.cs
│   │   ├── ClienteRepository.cs
│   │   ├── FuncionarioRepository.cs
│   │   └── EmprestimoRepository.cs
│   └── Migrations/
│       └── 20260416143820_InitialCreate
│
└── Library WebAPI/
    ├── Program.cs
    ├── appsettings.json
    └── Controllers/
```

## Modelo de Dados

### Entidades

**Autor**
- Id (PK)
- Nome (string, obrigatorio, max 200)
- CreatedAt (DateTime)
- Relacionamento: 1:N com Livro

**Livro**
- Id (PK)
- Titulo (string, obrigatorio, max 300)
- Status (StatusLivro - enum: Disponivel, Emprestado, Reservado)
- DataLocalizacao (DateTime)
- AutorId (FK para Autor)
- CreatedAt (DateTime)
- Relacionamento: 1:N com Emprestimo

**Cliente**
- Id (PK)
- Nome (string, obrigatorio, max 200)
- CPF (string, obrigatorio, max 14, unico)
- Telefone (string, obrigatorio, max 20)
- Email (string, obrigatorio, max 200, unico)
- CreatedAt (DateTime)
- Relacionamento: 1:N com Emprestimo

**Funcionario**
- Id (PK)
- Nome (string, obrigatorio, max 200)
- Cargo (CargoFuncionario - enum: Bibliotecario, Atendente, Administrador)
- Telefone (string, obrigatorio, max 20)
- CreatedAt (DateTime)
- Relacionamento: 1:N com Emprestimo

**Emprestimo**
- Id (PK)
- DataEmprestimo (DateTime, obrigatorio)
- DataDevolucao (DateTime, opcional)
- ClienteId (FK para Cliente, obrigatorio)
- FuncionarioId (FK para Funcionario, obrigatorio)
- LivroId (FK para Livro, obrigatorio)
- CreatedAt (DateTime)

### Relacionamentos

- Autor (1,N) Livro: Um autor pode ter varios livros
- Livro (1,N) Emprestimo: Um livro pode ter varios emprestimos
- Cliente (1,N) Emprestimo: Um cliente pode ter varios emprestimos
- Funcionario (1,N) Emprestimo: Um funcionario pode ter varios emprestimos

## Configuracao do Banco de Dados

- Tipo: SQLite
- Arquivo: ratings.db
- Migracao Inicial: 20260416143820_InitialCreate
- Tabelas: 5 (Autores, Livros, Clientes, Funcionarios, Emprestimos)
- Indices: Chaves primarias, estrangeiras e unicas

## Requisitos do Sistema

- .NET 10.0 ou superior
- Visual Studio 2022+ ou Rider
- SQLite (incluido no EF Core)

## Como Executar

1. Clonar ou abrir o repositorio
2. Abrir a solucao em Visual Studio ou Rider
3. Restaurar pacotes NuGet (automatico)
4. Executar "Library WebAPI" como projeto de inicializacao
5. A API estara disponivel em https://localhost:5001

## Endpoints da API

A API pode ser testada atraves de:
- Swagger OpenAPI em https://localhost:5001/openapi/v1.json
- Postman ou similar para testes manuais

## Banco de Dados

O banco de dados eh criado automaticamente na primeira execucao atraves do mecanismo de migracao do EF Core.
Para resetar o banco:
1. Deletar o arquivo ratings.db
2. Executar a aplicacao novamente

## Notas de Desenvolvimento

- Toda persistencia passa por repositorios (nao acesso direto ao DbContext)
- Configuracoes EF Core usam Fluent API em arquivos separados
- Injecao de dependencia centralizada em Program.cs
- Clean Architecture com separacao rigorosa de camadas

