# Projeto: Sistema de Controle de Estoque de Peças para Oficina

Projeto Final de Análise e Projeto de Sistemas Orientado a Objetos (UFERSA).
Prazo curto: priorize um MVP funcional, simples e fácil de explicar.

## Escopo (importante)
- O sistema trata SOMENTE do estoque de peças de uma oficina.
- NÃO implemente serviços, ordens de serviço, clientes, veículos, finanças, notas fiscais, compras ou fornecedores.
- Não adicione funcionalidades que não estejam nos requisitos. Se achar que falta algo, pergunte antes.

## Stack
- ASP.NET Core MVC (C#, .NET LTS atual), Entity Framework Core, SQLite.
- Interface: Razor + Bootstrap.
- Autenticação por cookie, senha com PasswordHasher, perfis: `Mecanico` e `ResponsavelEstoque`.
- Testes: xUnit.
- Não adicione bibliotecas além das necessárias.

## Fonte da verdade
- Diagramas em `docs/*.puml` e requisitos em `docs/requisitos.md` (RF01 a RF13 e RN01 a RN13).
- Use exatamente os nomes de classes, métodos, enums e relacionamentos dos diagramas de projeto.
- Se precisar divergir de um diagrama, NÃO mude em silêncio: pare e me diga o que muda e por quê.
- Ao final de cada fase, liste o que ficou diferente dos diagramas.

## Arquitetura
- Camadas: Controllers -> Services -> Repositories -> DbContext.
- Entidades: `Usuario`, `Categoria`, `Peca`, `Movimentacao`.
- Enums: `PerfilUsuario`, `TipoMovimentacao`, `StatusPeca`.
- As regras da própria peça ficam em `Peca`: `PossuiSaldo`, `Adicionar`, `Retirar`, `EstaAbaixoDoMinimo`, `AtualizarStatus`, `Desativar`, `Reativar`.
- Services dependem de interfaces de repositório, não do banco concreto.

## Regras de negócio que NÃO podem ser quebradas
- Quantidades usam `decimal` (litros e frações).
- Saldo só muda por `Adicionar()` e `Retirar()`, nunca por atribuição direta.
- Saída maior que o saldo é bloqueada com a mensagem "Saldo insuficiente".
- Quantidade de entrada ou saída deve ser maior que zero.
- Movimentações nunca são editadas nem apagadas (histórico imutável).
- Saldo e movimentação são gravados na MESMA transação.
- Status da peça derivado do saldo: Sem Estoque (saldo = 0), Estoque Baixo (0 < saldo <= mínimo), Disponível (saldo > mínimo), Inativa.
- Peça nasce com saldo zero. Só pode ser desativada com saldo zero. Exclusão é lógica (Inativa).
- Peça inativa não recebe movimentações e não aparece na consulta comum.
- Código da peça é único.
- Preço unitário não pode ser negativo e usa duas casas decimais.
- Cada movimentação guarda o preço unitário e o saldo após o lançamento; seu valor total é quantidade vezes o preço registrado.
- Somente `ResponsavelEstoque` cadastra, altera e desativa peças e registra movimentações. `Mecanico` apenas consulta.

## Estilo de código
- Código simples, nomes em português nos termos do domínio (Peca, Movimentacao, EstoqueMinimo).
- Comentários curtos em português nos pontos de regra de negócio, indicando a regra (ex.: `// RN01`).
- Mensagens de erro claras ao usuário.
- Dados de exemplo (seed): 2 usuários (um de cada perfil), algumas categorias e cerca de 10 peças, incluindo "Água destilada" (litros).

## Forma de trabalho
- Trabalhe por fases, uma de cada vez. Antes de implementar, mostre um plano curto (arquivos a criar ou alterar).
- Garanta que o projeto compila e roda ao final de cada fase.
- Explique em poucas linhas o que foi feito, para que eu consiga justificar o código na apresentação.
