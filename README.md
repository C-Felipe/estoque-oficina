# Sistema de Controle de Estoque de Peças para Oficina

Aplicação web para cadastrar e consultar peças e categorias, acompanhar saldos e
preços, calcular valores em estoque e registrar entradas, saídas e histórico de
movimentações com snapshots de preço e saldo. O sistema não controla serviços,
ordens de serviço, clientes, veículos, compras ou fornecedores.

## Tecnologias

- ASP.NET Core MVC e Razor
- C# e .NET 11
- Entity Framework Core
- SQLite
- Bootstrap
- Autenticação por cookie e senhas protegidas com `PasswordHasher`
- Testes automatizados com xUnit

## Pré-requisitos

- .NET SDK 11.0 ou mais recente que ofereça suporte ao target `net11.0`
- Windows, Linux ou macOS

Confira o SDK instalado:

```bash
dotnet --list-sdks
```

## Baixar o projeto

```bash
git clone https://github.com/C-Felipe/estoque-oficina.git
cd estoque-oficina
```

## Executar

Na raiz do repositório:

```bash
dotnet run --project src/EstoqueOficina
```

Na inicialização, o sistema aplica as migrations, cria o banco SQLite
(`src/EstoqueOficina/estoque-oficina.db` por padrão) e insere os dados de
demonstração de forma idempotente. O conjunto contém 10 peças, incluindo
Água destilada em litros, saldos disponíveis, baixos e zerados, e movimentações
de entrada e saída no histórico.

## Usuários de demonstração

| Perfil | Login | Senha |
|---|---|---|
| Mecânico | `mecanico` | `Mecanico123!` |
| Responsável pelo Estoque | `estoque` | `Estoque123!` |

O Mecânico pode consultar peças e saldos. O Responsável pelo Estoque também
pode gerenciar peças e categorias, registrar movimentações e consultar o histórico.

## Testes

Na raiz do repositório:

```bash
dotnet test
```

## Estrutura de pastas

```text
docs/                         Requisitos, diagramas UML e correspondência código-UML
src/EstoqueOficina/
  Controllers/                Endpoints MVC e políticas de acesso
  Data/                       DbContext, migrations e inicialização/seed
  ModelBinding/               Conversão de preço em formato pt-BR
  Models/                     Entidades, enums, DTOs e view models
  Repositories/               Interfaces e persistência com EF Core/SQLite
  Services/                   Regras de aplicação e casos de uso
  Views/                      Telas Razor
  wwwroot/                    Bootstrap, JavaScript e estilos
tests/EstoqueOficina.Tests/   Testes xUnit
```
