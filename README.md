# Estoque Oficina

Aplicação ASP.NET Core MVC para controle de estoque de peças de uma oficina mecânica.

## Como rodar

Na raiz do repositório, execute:

```bash
dotnet run --project src/EstoqueOficina
```

Na primeira inicialização, o sistema cria o banco SQLite, aplica as migrations e
insere dados de demonstração. As credenciais iniciais são:

| Perfil | Login | Senha |
|---|---|---|
| Mecânico | `mecanico` | `Mecanico123!` |
| Responsável pelo Estoque | `estoque` | `Estoque123!` |

As senhas são armazenadas com hash. O seed pode ser executado novamente sem
duplicar os dados de demonstração.
