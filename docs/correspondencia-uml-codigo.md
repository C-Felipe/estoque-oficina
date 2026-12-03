# Correspondência entre UML e código

Este documento relaciona as classes do diagrama de projeto com os arquivos de
implementação e resume onde as regras de negócio são aplicadas.

## Classes do diagrama de projeto

| Classe no diagrama | Arquivo(s) no código |
|---|---|
| `PerfilUsuario` | `src/EstoqueOficina/Models/PerfilUsuario.cs` |
| `TipoMovimentacao` | `src/EstoqueOficina/Models/TipoMovimentacao.cs` |
| `StatusPeca` | `src/EstoqueOficina/Models/StatusPeca.cs` |
| `Usuario` | `src/EstoqueOficina/Models/Usuario.cs` |
| `Categoria` | `src/EstoqueOficina/Models/Categoria.cs` |
| `Peca` | `src/EstoqueOficina/Models/Peca.cs` |
| `Movimentacao` | `src/EstoqueOficina/Models/Movimentacao.cs` |
| `PecaDTO` | `src/EstoqueOficina/Models/PecaDTO.cs` |
| `ResultadoMovimentacao` | `src/EstoqueOficina/Models/ResultadoMovimentacao.cs` |
| `LoginViewModel` | `src/EstoqueOficina/Models/LoginViewModel.cs` |
| `CategoriaCadastroViewModel` | `src/EstoqueOficina/Models/CategoriaCadastroViewModel.cs` |
| `ConsultaPecasViewModel` | `src/EstoqueOficina/Models/ConsultaPecasViewModel.cs` |
| `HistoricoMovimentacoesViewModel` | `src/EstoqueOficina/Models/HistoricoMovimentacoesViewModel.cs` |
| `MovimentacaoFormularioViewModel` | `src/EstoqueOficina/Models/MovimentacaoFormularioViewModel.cs` |
| `ErrorViewModel` | `src/EstoqueOficina/Models/ErrorViewModel.cs` |
| `PrecoUnitarioModelBinder` | `src/EstoqueOficina/ModelBinding/PrecoUnitarioModelBinder.cs` |
| `AutenticacaoService` | `src/EstoqueOficina/Services/AutenticacaoService.cs` |
| `CategoriaService` | `src/EstoqueOficina/Services/CategoriaService.cs` |
| `PecaService` | `src/EstoqueOficina/Services/PecaService.cs` |
| `MovimentacaoService` | `src/EstoqueOficina/Services/MovimentacaoService.cs` |
| `IUsuarioRepository` | `src/EstoqueOficina/Repositories/IUsuarioRepository.cs` |
| `ICategoriaRepository` | `src/EstoqueOficina/Repositories/ICategoriaRepository.cs` |
| `IPecaRepository` | `src/EstoqueOficina/Repositories/IPecaRepository.cs` |
| `IMovimentacaoRepository` | `src/EstoqueOficina/Repositories/IMovimentacaoRepository.cs` |
| `ITransacaoRepository` | `src/EstoqueOficina/Repositories/ITransacaoRepository.cs` |
| `UsuarioRepository` | `src/EstoqueOficina/Repositories/UsuarioRepository.cs` |
| `CategoriaRepository` | `src/EstoqueOficina/Repositories/CategoriaRepository.cs` |
| `PecaRepository` | `src/EstoqueOficina/Repositories/PecaRepository.cs` |
| `MovimentacaoRepository` | `src/EstoqueOficina/Repositories/MovimentacaoRepository.cs` |
| `TransacaoRepository` | `src/EstoqueOficina/Repositories/TransacaoRepository.cs` |
| `AppDbContext` | `src/EstoqueOficina/Data/AppDbContext.cs` |
| `AppDbInitializer` | `src/EstoqueOficina/Data/AppDbInitializer.cs` |
| `PecaSeed` (record privado) | `src/EstoqueOficina/Data/AppDbInitializer.cs` |
| `AccountController` | `src/EstoqueOficina/Controllers/AccountController.cs` |
| `CategoriasController` | `src/EstoqueOficina/Controllers/CategoriasController.cs` |
| `HomeController` | `src/EstoqueOficina/Controllers/HomeController.cs` |
| `PecaController` | `src/EstoqueOficina/Controllers/PecaController.cs` |
| `MovimentacaoController` | `src/EstoqueOficina/Controllers/MovimentacaoController.cs` |

O diagrama representa as classes de domínio e aplicação; classes geradas pelas
migrations do EF Core foram deixadas fora. `Program.cs` é o ponto de composição: registra SQLite, repositórios, serviços,
autenticação por cookie, autorização e a inicialização do banco.

## Divergências identificadas e sincronizadas nesta fase

- `Peca` e `PecaDTO` receberam `PrecoUnitario`; `Peca.AtualizarPrecoUnitario` aplica a regra de valor não negativo e até duas casas.
- `Movimentacao` passou a guardar `PrecoUnitario` e `SaldoApos`; `ValorTotal` é derivado e não persistido.
- `MovimentacaoFormularioViewModel` inclui o preço opcional de entrada, interpretado por `PrecoUnitarioModelBinder`.
- `MovimentacaoService.RegistrarEntrada` recebe o preço opcional; `PecaService` também usa o helper privado `ObterPrecoUnitario`.
- `PecaSeed` inclui preços para as peças de demonstração.
- Essas diferenças agora constam nos diagramas 02, 03 e 04. O diagrama 06 não mudou, pois as regras de preço não alteram os estados da peça.

## Requisitos RF11 a RF13

| Requisito | Implementação |
|---|---|
| RF11 — cadastrar/editar preço unitário | `PecaService.Cadastrar` e `PecaService.Atualizar` usam `Peca.AtualizarPrecoUnitario`; formulários em `Views/Peca/Formulario.cshtml`. |
| RF12 — exibir preço e valor em estoque | `PecaController.Index` e `PecaController.Consultar`; `Views/Peca/Index.cshtml` calcula o total geral e `Views/Peca/Consultar.cshtml` apresenta o preço e o valor da peça. |
| RF13 — valores e saldo no histórico | `Movimentacao` guarda os snapshots e calcula `ValorTotal`; `Views/Movimentacao/Historico.cshtml` apresenta preço unitário, valor total e saldo após com a unidade. |

## Regras de negócio RN01 a RN10

| Regra | Implementação |
|---|---|
| RN01 — saldo suficiente | `Peca.PossuiSaldo` e `Peca.Retirar` em `Models/Peca.cs`; a saída também verifica o saldo em `Services/MovimentacaoService.cs`, método `RegistrarSaida`. Teste: `MovimentacaoServiceTests.RegistrarSaida_SaldoInsuficiente_NaoAlteraSaldoNemGravaMovimentacao`. |
| RN02 — quantidade positiva | `Peca.Adicionar` e `Peca.Retirar` em `Models/Peca.cs`; validação do formulário em `Controllers/MovimentacaoController.cs`, método `Registrar`. Teste: `MovimentacaoServiceTests.RegistrarMovimentacao_QuantidadeNaoPositiva_ERecusada`. |
| RN03 — saldo automático | `Peca.Adicionar` e `Peca.Retirar` em `Models/Peca.cs`; `MovimentacaoService.RegistrarEntrada` e `RegistrarSaida` persistem a mudança sem aceitar saldo informado no formulário. Testes: saída suficiente e entrada em peça sem estoque em `MovimentacaoServiceTests.cs`. |
| RN04 — histórico imutável | `Models/Movimentacao.cs` usa setters privados; `Repositories/IMovimentacaoRepository.cs` e `MovimentacaoRepository.cs` oferecem gravação e consulta, sem edição ou remoção; gravação em `MovimentacaoService.RegistrarEntrada` e `RegistrarSaida`. Teste: `MovimentacaoRepositoryEServico_NaoExibemOperacoesDeEdicaoNemRemocao`. |
| RN05 — estoque mínimo/alerta | `Peca.EstaAbaixoDoMinimo` em `Models/Peca.cs`; resultado calculado por `MovimentacaoService.RegistrarEntrada` e `RegistrarSaida`; `MovimentacaoController.Registrar` envia o alerta à tela. Teste: `RegistrarSaida_SaldoFicaNoMinimo_GeraAlertaEAtualizaStatus`. |
| RN06 — código único | `PecaService.Cadastrar` verifica `IPecaRepository.CodigoExiste`; índice único no banco em `Data/AppDbContext.cs`. Teste: `PecaServiceTests.Cadastrar_CodigoDuplicado_BloqueiaCadastro`. |
| RN07 — permissões por perfil | Políticas `SomenteResponsavel` e `QualquerPerfil` em `Program.cs`; atributos `[Authorize]` em `PecaController`, `MovimentacaoController` e `CategoriasController`. Teste CT05: `AutorizacaoPerfilTests.SomenteResponsavel_MecanicoNegadoEResponsavelAutorizado`. |
| RN08 — desativação | `Peca.Desativar`, `Peca.Reativar` e validação de peça ativa em `Models/Peca.cs`; consultas comuns filtram inativas em `Repositories/PecaRepository.cs`, método `BuscarPorNome`; `MovimentacaoService` rejeita peças inativas. Testes: `PecaServiceTests.Desativar_ComSaldoPositivo_BloqueiaOperacao`, `Reativar_PecaInativa_RetornaParaSemEstoque` e testes de peça inativa em `MovimentacaoServiceTests.cs`/`PecaRepositoryTests.cs`. |
| RN09 — saldo inicial zero | O construtor de `Peca` inicia `QuantidadeAtual` em zero em `Models/Peca.cs`; `PecaService.Cadastrar` não recebe saldo. Teste: `PecaServiceTests.Cadastrar_PecaNova_NasceSemEstoque`. |
| RN10 — status derivado | `Peca.AtualizarStatus` e `Peca.EstaAbaixoDoMinimo` em `Models/Peca.cs`; atualização após cadastro/edição e movimentações em `PecaService` e `MovimentacaoService`. Testes de estados em `PecaTests` e `MovimentacaoServiceTests`. |

## Regras de negócio RN11 a RN13

| Regra | Implementação |
|---|---|
| RN11 — preço não negativo, duas casas | `Peca.AtualizarPrecoUnitario` em `Models/Peca.cs`; validação de formulário em `Models/PecaDTO.cs` e parsing pt-BR em `ModelBinding/PrecoUnitarioModelBinder.cs`. Testes: `PecaDTOTests.Validar_PrecoNegativoOuComMaisDeDuasCasas_RetornaErro`, `PecaServiceTests.Cadastrar_PrecoNegativoOuComMaisDeDuasCasas_Recusa` e `PecaDTOTests.ConverterPreco_AceitaFormatoPtBr`. |
| RN12 — preço e saldo após imutáveis | O construtor de `Movimentacao` captura o preço vigente e o saldo da peça depois de `Adicionar`/`Retirar`; persistência em `MovimentacaoService.RegistrarEntrada` e `RegistrarSaida`. Teste: `MovimentacaoServiceTests.RegistrarEntrada_PrecoInformadoAtualizaPecaESnapshotDoHistorico`. |
| RN13 — total calculado pelo snapshot | `Movimentacao.ValorTotal` é calculado como `Quantidade * PrecoUnitario`; teste de total em `MovimentacaoServiceTests.RegistrarSaida_ComSaldoSuficiente_AtualizaSaldoEGravaMovimentacao` e `RegistrarEntrada_PrecoInformadoAtualizaPecaESnapshotDoHistorico`. |

## Cenários CT01 a CT05

| Cenário | Teste |
|---|---|
| CT01 — saída com saldo suficiente | `MovimentacaoServiceTests.RegistrarSaida_ComSaldoSuficiente_AtualizaSaldoEGravaMovimentacao` |
| CT02 — saída com saldo insuficiente | `MovimentacaoServiceTests.RegistrarSaida_SaldoInsuficiente_NaoAlteraSaldoNemGravaMovimentacao` |
| CT03 — alerta de estoque baixo | `MovimentacaoServiceTests.RegistrarSaida_SaldoFicaNoMinimo_GeraAlertaEAtualizaStatus` |
| CT04 — entrada em peça recém-cadastrada/sem saldo | `MovimentacaoServiceTests.RegistrarEntrada_PecaSemEstoque_TornaSaldoDisponivel` |
| CT05 — restrição de perfil | `AutorizacaoPerfilTests.SomenteResponsavel_MecanicoNegadoEResponsavelAutorizado` |
