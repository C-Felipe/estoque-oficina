# Requisitos – Sistema de Controle de Estoque de Peças para Oficina

Este arquivo é a fonte da verdade dos requisitos. O código e os diagramas (`docs/*.puml`) devem ser consistentes com ele.

## 1. Escopo

- O sistema trata SOMENTE do estoque de peças de uma oficina mecânica.
- Substitui o caderno onde hoje se anotam as retiradas (ex.: 4 litros de água destilada).
- Fora do escopo: serviços, ordens de serviço, clientes, veículos, finanças, notas fiscais, compras e fornecedores.

## 2. Atores

- **Mecânico:** consulta peças e saldos. Não altera o estoque.
- **Responsável pelo Estoque:** gerencia o cadastro de peças e categorias, registra entradas e saídas e consulta o histórico. Também pode consultar peças.

## 3. Requisitos funcionais

| ID | Requisito | Ator | Caso de uso |
|----|-----------|------|-------------|
| RF01 | **Autenticar usuário:** login com usuário e senha, identificando o perfil (Mecânico ou Responsável pelo Estoque). | Ambos | UC01 Autenticar |
| RF02 | **Cadastrar peça:** informar código, nome, unidade de medida, estoque mínimo e categoria. A peça nasce com saldo zero. | Responsável | UC03 Gerenciar peças |
| RF03 | **Consultar peças e saldo:** buscar por nome ou código e ver a quantidade disponível e o status. | Ambos | UC02 Consultar peças e saldo |
| RF04 | **Atualizar peça:** alterar nome, unidade de medida, estoque mínimo e categoria. | Responsável | UC03 Gerenciar peças |
| RF05 | **Desativar peça:** desativar uma peça que não é mais usada (exclusão lógica, preservando o histórico). | Responsável | UC03 Gerenciar peças |
| RF06 | **Registrar entrada:** registrar a chegada de uma quantidade de uma peça, com observação opcional. O saldo aumenta. | Responsável | UC04 Registrar entrada de peça |
| RF07 | **Registrar saída:** registrar a retirada de uma quantidade de uma peça, com observação opcional. O saldo diminui. | Responsável | UC05 Registrar saída de peça |
| RF08 | **Consultar histórico de movimentações:** listar entradas e saídas, filtrando por peça. | Responsável | UC06 Consultar histórico |
| RF09 | **Alertar estoque baixo:** exibir alerta quando uma movimentação deixar o saldo igual ou abaixo do estoque mínimo. | Sistema | UC08 Alertar estoque baixo |
| RF10 | **Gerenciar categorias:** cadastrar e listar categorias de peças (ex.: lubrificantes, filtros, fixação). | Responsável | UC03 Gerenciar peças |
| RF11 | **Cadastrar e editar preço unitário:** informar e atualizar o preço unitário da peça. | Responsável | UC03 Gerenciar peças |
| RF12 | **Exibir valores do estoque:** na consulta e na lista de peças, exibir o preço unitário e o valor em estoque (saldo multiplicado pelo preço unitário). | Ambos (consulta) / Responsável (lista) | UC02 Consultar peças e saldo / UC03 Gerenciar peças |
| RF13 | **Consultar valores no histórico:** cada movimentação exibe o preço unitário da época, o valor total e o saldo após a movimentação. | Responsável | UC06 Consultar histórico |

## 4. Regras de negócio

| ID | Regra |
|----|-------|
| RN01 | **Saldo suficiente:** uma saída não pode ser maior que o saldo disponível da peça. Mensagem: "Saldo insuficiente". |
| RN02 | **Quantidade válida:** a quantidade de uma entrada ou saída deve ser maior que zero. |
| RN03 | **Saldo automático:** o saldo é atualizado automaticamente a cada movimentação e nunca é digitado à mão. |
| RN04 | **Histórico imutável:** toda movimentação registra tipo, quantidade, data e hora, peça, responsável e observação, e não pode ser editada nem excluída. |
| RN05 | **Estoque mínimo:** quando o saldo for menor ou igual ao estoque mínimo, o sistema gera alerta e a peça passa ao estado "Estoque Baixo". |
| RN06 | **Código único:** não podem existir duas peças com o mesmo código. |
| RN07 | **Permissões por perfil:** somente o Responsável cadastra, altera e desativa peças e registra movimentações. O Mecânico apenas consulta. |
| RN08 | **Desativação:** uma peça só pode ser desativada com saldo zero. Peça inativa não recebe movimentações e não aparece na consulta comum. |
| RN09 | **Saldo inicial:** toda peça é cadastrada com saldo zero. O primeiro estoque entra por "Registrar entrada". |
| RN10 | **Status da peça:** derivado do saldo: Sem Estoque (saldo = 0), Estoque Baixo (0 < saldo <= mínimo) ou Disponível (saldo > mínimo). Inativa é um estado à parte (RN08). |
| RN11 | **Preço válido:** o preço unitário da peça não pode ser negativo; usa `decimal` com duas casas decimais. |
| RN12 | **Snapshot da movimentação:** cada movimentação imutável guarda o preço unitário vigente no lançamento e o saldo após a movimentação. Alterações posteriores no preço da peça não modificam o histórico. |
| RN13 | **Valor total da movimentação:** corresponde à quantidade movimentada multiplicada pelo preço unitário registrado naquela movimentação. |

## 5. Requisitos não funcionais

- **Usabilidade:** a consulta de uma peça deve exigir poucos passos (busca e lista com o saldo).
- **Persistência:** dados em banco de dados (SQLite) que permanecem após fechar o sistema.
- **Confiabilidade:** saldo e movimentação são gravados na mesma transação.
- **Segurança básica:** senhas armazenadas com hash e funções restritas por perfil.
- **Tipo numérico:** quantidades e preços usam `decimal`; o preço unitário tem duas casas decimais e a interface aceita e apresenta valores em formato pt-BR.
- **Interface responsiva, utilizável em celular, para consulta rápida de peças pelo mecânico.**

## 6. Modelo de domínio (resumo)

- **Usuario:** nome, login, senha (hash), perfil (`PerfilUsuario`).
- **Categoria:** nome.
- **Peca:** código, nome, unidade de medida, quantidade atual, estoque mínimo, preço unitário, status (`StatusPeca`).
- **Movimentacao:** tipo (`TipoMovimentacao`: ENTRADA ou SAIDA), quantidade, data e hora, observação, preço unitário da época, saldo após e valor total derivado.
- **Relações:** Categoria 1..* Peca; Peca 1..* Movimentacao; Usuario 1..* Movimentacao.

## 7. Ciclo de vida da peça (estados)

- **Sem Estoque** (estado inicial, saldo = 0) -> entrada -> **Estoque Baixo** ou **Disponível**, conforme o novo saldo.
- **Disponível** -> saída -> **Estoque Baixo** ou **Sem Estoque**.
- **Estoque Baixo** -> entrada -> **Disponível**; -> saída -> **Sem Estoque** (saldo = 0).
- **Sem Estoque** -> desativar -> **Inativa**; **Inativa** -> reativar -> **Sem Estoque**.

## 8. Rastreabilidade

| Requisito | Diagramas relacionados |
|-----------|------------------------|
| RF06, RF07 | Casos de uso, classes de projeto, sequência (saída), atividades (saída) |
| RN01, RN02 | Sequência e atividades (decisões "Saldo suficiente?") |
| RN05, RN10 | Atividades (alerta) e estados (transições) |
| RN07 | Casos de uso (atores x casos de uso) |
| RF11, RF12, RF13, RN11, RN12, RN13 | Classes de projeto, sequência (entrada e saída) |

## 9. Cenários de teste previstos

- **CT01:** saída com saldo suficiente (RF07, RN03).
- **CT02:** saída bloqueada por saldo insuficiente (RN01).
- **CT03:** alerta de estoque baixo (RF09, RN05, RN10).
- **CT04:** entrada em peça recém-cadastrada (RF06, RN03).
- **CT05:** restrição de perfil para o Mecânico (RN07).
- **CT06:** saldo após registrado corretamente em uma entrada.
- **CT07:** saldo após registrado corretamente em uma saída.
- **CT08:** preço unitário da movimentação permanece igual após alterar o preço da peça (RN12).
- **CT09:** preço unitário negativo é recusado (RN11).
- **CT10:** valor total da movimentação corresponde a quantidade multiplicada pelo preço unitário histórico (RN13).
