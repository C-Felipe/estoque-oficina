    ﻿using EstoqueOficina.Models;

    namespace EstoqueOficina.Tests;

    public class PecaTests
    {
        [Fact]
        public void AdicionarEAtualizarStatus_UsaSaldoDecimalEEstoqueMinimo()
        {
            var peca = CriarPeca();

            peca.Adicionar(1.25m);

            Assert.Equal(1.25m, peca.QuantidadeAtual);
            Assert.Equal(StatusPeca.ESTOQUE_BAIXO, peca.Status);
            Assert.True(peca.EstaAbaixoDoMinimo());

            peca.Adicionar(1m);

            Assert.Equal(2.25m, peca.QuantidadeAtual);
            Assert.Equal(StatusPeca.DISPONIVEL, peca.Status);
            Assert.False(peca.EstaAbaixoDoMinimo());
        }

        [Fact]
        public void Retirar_MaiorQueSaldo_LancaSaldoInsuficienteSemAlterarSaldo()
        {
            var peca = CriarPeca();
            peca.Adicionar(2m);

            var excecao = Assert.Throws<InvalidOperationException>(() => peca.Retirar(2.1m));

            Assert.Equal("Saldo insuficiente", excecao.Message);
            Assert.Equal(2m, peca.QuantidadeAtual);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void AdicionarOuRetirar_QuantidadeNaoPositiva_LancaExcecao(decimal quantidade)
        {
            var peca = CriarPeca();

            Assert.Throws<ArgumentOutOfRangeException>(() => peca.Adicionar(quantidade));
            Assert.Throws<ArgumentOutOfRangeException>(() => peca.Retirar(quantidade));
        }

        [Fact]
        public void Desativar_ExigeSaldoZeroEImpedeMovimentacaoAteReativar()
        {
            var peca = CriarPeca();
            peca.Adicionar(1m);

            Assert.Throws<InvalidOperationException>(() => peca.Desativar());

            peca.Retirar(1m);
            peca.Desativar();
            Assert.Equal(StatusPeca.INATIVA, peca.Status);
            Assert.Throws<InvalidOperationException>(() => peca.Adicionar(1m));

            peca.Reativar();
            Assert.Equal(StatusPeca.SEM_ESTOQUE, peca.Status);
        }

        [Fact]
        public void Movimentacao_NaoPodeSerRegistradaParaPecaInativa()
        {
            var peca = CriarPeca();
            peca.Desativar();
            var usuario = new Usuario("Responsável", "estoque", "hash", PerfilUsuario.RESPONSAVEL_ESTOQUE);

            var excecao = Assert.Throws<InvalidOperationException>(() =>
                new Movimentacao(TipoMovimentacao.ENTRADA, 1m, DateTime.UtcNow, null, peca, usuario));

            Assert.Equal("Peças inativas não recebem movimentações.", excecao.Message);
        }

        private static Peca CriarPeca() => new("PEC-001", "Peça de teste", "L", 2m, 1);
    }
