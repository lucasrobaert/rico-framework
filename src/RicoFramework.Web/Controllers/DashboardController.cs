using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using RicoFramework.Web.Domain.Enums;
using RicoFramework.Web.Models.ViewModels;

namespace RicoFramework.Web.Controllers
{
    public class DashboardController : RicoControllerBase
    {
        public ActionResult Index()
        {
            var usuarioId = UsuarioAtualId;
            var hoje = DateTime.Today;
            var inicioMes = new DateTime(hoje.Year, hoje.Month, 1);
            var fimMes = inicioMes.AddMonths(1);

            // Eager loading: contas + lancamentos de origem/destino, necessarios para SaldoAtual.
            var contas = Db.ContasBancarias
                .Include(c => c.LancamentosOrigem)
                .Include(c => c.LancamentosDestino)
                .Where(c => c.UsuarioId == usuarioId)
                .ToList();

            var model = new DashboardViewModel
            {
                SaldoConsolidado = contas.Sum(c => c.SaldoAtual)
            };

            foreach (var conta in contas)
            {
                model.Contas.Add(new ContaResumoViewModel
                {
                    Id = conta.Id,
                    Nome = conta.Nome,
                    Tipo = conta.Tipo.ToString(),
                    SaldoAtual = conta.SaldoAtual
                });
            }

            var contaIds = contas.Select(c => c.Id).ToList();

            var lancamentosDoMes = Db.Lancamentos
                .Where(l => contaIds.Contains(l.ContaBancariaOrigemId) && l.Data >= inicioMes && l.Data < fimMes)
                .ToList();

            model.ReceitasMes = lancamentosDoMes.Where(l => l.Tipo == TipoLancamento.Receita).Sum(l => l.Valor);
            model.DespesasMes = lancamentosDoMes.Where(l => l.Tipo == TipoLancamento.Despesa).Sum(l => l.Valor);

            model.GastosPorCategoria = lancamentosDoMes
                .Where(l => l.Tipo == TipoLancamento.Despesa)
                .GroupBy(l => l.CategoriaId)
                .Select(g => new
                {
                    CategoriaId = g.Key,
                    Total = g.Sum(l => l.Valor)
                })
                .OrderByDescending(g => g.Total)
                .Join(Db.Categorias, g => g.CategoriaId, c => c.Id, (g, c) => new GastoPorCategoriaViewModel
                {
                    Categoria = c.Nome,
                    Total = g.Total
                })
                .ToList();

            // Explicit loading da categoria de cada orcamento do mes.
            var orcamentos = Db.Orcamentos
                .Where(o => o.UsuarioId == usuarioId && o.Mes == hoje.Month && o.Ano == hoje.Year)
                .ToList();

            foreach (var orcamento in orcamentos)
            {
                Db.Entry(orcamento).Reference(o => o.Categoria).Load();

                var realizado = lancamentosDoMes
                    .Where(l => l.Tipo == TipoLancamento.Despesa && l.CategoriaId == orcamento.CategoriaId)
                    .Sum(l => l.Valor);

                orcamento.ValorRealizado = realizado;

                model.OrcamentosDoMes.Add(new OrcamentoResumoViewModel
                {
                    Id = orcamento.Id,
                    Categoria = orcamento.Categoria.Nome,
                    ValorPlanejado = orcamento.ValorPlanejado,
                    ValorRealizado = orcamento.ValorRealizado,
                    PercentualConsumido = orcamento.PercentualConsumido
                });
            }

            return View(model);
        }
    }
}
