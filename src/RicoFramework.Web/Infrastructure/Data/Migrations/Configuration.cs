using System;
using System.Data.Entity.Migrations;
using System.Linq;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using RicoFramework.Web.Domain.Entities;
using RicoFramework.Web.Domain.Enums;
using RicoFramework.Web.Domain.Identity;

namespace RicoFramework.Web.Infrastructure.Data.Migrations
{
    /// <summary>
    /// Ponto de entrada das EF6 Code First Migrations. Migracoes automaticas ficam habilitadas
    /// (dev/demo): qualquer alteracao aditiva no modelo (nova entidade, nova coluna) e aplicada
    /// direto no banco na proxima requisicao, sem precisar rodar Add-Migration manualmente a
    /// cada ajuste. Para producao, prefira desabilitar isso e usar migrations versionadas
    /// (Add-Migration/Update-Database) — veja o README.
    /// </summary>
    internal sealed class Configuration : DbMigrationsConfiguration<ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
        }

        protected override void Seed(ApplicationDbContext context)
        {
            var categorias = SeedCategorias(context);
            var usuario = SeedUsuarioDemo(context);
            SeedContasECartoes(context, usuario, categorias);
        }

        private Categoria[] SeedCategorias(ApplicationDbContext context)
        {
            Func<string, TipoCategoria, Categoria, Categoria> cat = (nome, tipo, pai) =>
            {
                var existente = context.Categorias.Local
                    .FirstOrDefault(c => c.Nome == nome && c.CategoriaPai == pai);
                if (existente != null) return existente;

                var nova = new Categoria { Nome = nome, Tipo = tipo, CategoriaPai = pai };
                context.Categorias.Add(nova);
                return nova;
            };

            var salario = cat("Salario", TipoCategoria.Receita, null);
            var outrasReceitas = cat("Outras Receitas", TipoCategoria.Receita, null);

            var moradia = cat("Moradia", TipoCategoria.Despesa, null);
            cat("Aluguel", TipoCategoria.Despesa, moradia);
            cat("Contas (Agua/Luz/Internet)", TipoCategoria.Despesa, moradia);

            var alimentacao = cat("Alimentacao", TipoCategoria.Despesa, null);
            cat("Supermercado", TipoCategoria.Despesa, alimentacao);
            cat("Restaurantes", TipoCategoria.Despesa, alimentacao);

            var transporte = cat("Transporte", TipoCategoria.Despesa, null);
            cat("Combustivel", TipoCategoria.Despesa, transporte);
            cat("Transporte por App", TipoCategoria.Despesa, transporte);

            var lazer = cat("Lazer", TipoCategoria.Despesa, null);
            cat("Assinaturas", TipoCategoria.Despesa, lazer);

            cat("Saude", TipoCategoria.Despesa, null);

            context.SaveChanges();

            return new[] { salario, outrasReceitas, moradia, alimentacao, transporte, lazer };
        }

        private Usuario SeedUsuarioDemo(ApplicationDbContext context)
        {
            const string email = "demo@rico.local";

            var usuario = context.Usuarios.FirstOrDefault(u => u.Email == email);
            if (usuario == null)
            {
                usuario = new Usuario { Nome = "Usuario Demo", Email = email };
                context.Usuarios.Add(usuario);
                context.SaveChanges();
            }

            var userStore = new UserStore<ApplicationUser>(context);
            var userManager = new UserManager<ApplicationUser>(userStore);

            var appUser = userManager.FindByEmail(email);
            if (appUser == null)
            {
                appUser = new ApplicationUser { UserName = email, Email = email, UsuarioId = usuario.Id };
                var resultado = userManager.Create(appUser, "Demo@123");
                if (resultado.Succeeded)
                {
                    usuario.ApplicationUserId = appUser.Id;
                    context.SaveChanges();
                }
            }

            return usuario;
        }

        private void SeedContasECartoes(ApplicationDbContext context, Usuario usuario, Categoria[] categorias)
        {
            if (context.ContasBancarias.Any(c => c.UsuarioId == usuario.Id))
                return;

            var salario = categorias[0];
            var supermercado = context.Categorias.Local.FirstOrDefault(c => c.Nome == "Supermercado")
                ?? context.Categorias.First(c => c.Nome == "Supermercado");

            var contaCorrente = new ContaBancaria
            {
                Nome = "Conta Corrente",
                Tipo = TipoConta.Corrente,
                SaldoInicial = 2500m,
                UsuarioId = usuario.Id
            };
            var poupanca = new ContaBancaria
            {
                Nome = "Poupanca",
                Tipo = TipoConta.Poupanca,
                SaldoInicial = 8000m,
                UsuarioId = usuario.Id
            };

            context.ContasBancarias.Add(contaCorrente);
            context.ContasBancarias.Add(poupanca);
            context.SaveChanges();

            context.Lancamentos.Add(new Lancamento
            {
                Descricao = "Salario",
                Valor = 6000m,
                Data = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 5),
                Tipo = TipoLancamento.Receita,
                ContaBancariaOrigemId = contaCorrente.Id,
                CategoriaId = salario.Id
            });
            context.Lancamentos.Add(new Lancamento
            {
                Descricao = "Compras do mes",
                Valor = 850m,
                Data = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 10),
                Tipo = TipoLancamento.Despesa,
                ContaBancariaOrigemId = contaCorrente.Id,
                CategoriaId = supermercado.Id
            });

            var cartao = new CartaoCredito
            {
                Nome = "Cartao Principal",
                Limite = 5000m,
                DiaFechamento = 20,
                DiaVencimento = 27,
                UsuarioId = usuario.Id
            };
            context.CartoesCredito.Add(cartao);
            context.SaveChanges();

            var fatura = new Fatura
            {
                CartaoCreditoId = cartao.Id,
                MesReferencia = DateTime.Today.Month,
                AnoReferencia = DateTime.Today.Year,
                DataFechamento = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 20),
                DataVencimento = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 27),
                Status = StatusFatura.Aberta
            };
            context.Faturas.Add(fatura);
            context.SaveChanges();

            context.ItensFatura.Add(new ItemFatura
            {
                Descricao = "Notebook (1/3)",
                Valor = 999.99m,
                DataCompra = DateTime.Today,
                CompraId = Guid.NewGuid(),
                NumeroParcela = 1,
                TotalParcelas = 3,
                FaturaId = fatura.Id,
                CategoriaId = supermercado.Id
            });

            var meta = new MetaFinanceira
            {
                Nome = "Reserva de Emergencia",
                ValorAlvo = 20000m,
                Prazo = DateTime.Today.AddMonths(12),
                UsuarioId = usuario.Id
            };
            context.MetasFinanceiras.Add(meta);
            context.SaveChanges();

            context.AportesMeta.Add(new AporteMeta { Data = DateTime.Today, Valor = 500m, MetaFinanceiraId = meta.Id });

            context.Orcamentos.Add(new Orcamento
            {
                Mes = DateTime.Today.Month,
                Ano = DateTime.Today.Year,
                ValorPlanejado = 1000m,
                UsuarioId = usuario.Id,
                CategoriaId = supermercado.Id
            });

            context.SaveChanges();
        }
    }
}
