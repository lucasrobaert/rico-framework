using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using RicoFramework.Web.Domain.Entities;
using RicoFramework.Web.Domain.Enums;
using RicoFramework.Web.Models.ViewModels;

namespace RicoFramework.Web.Controllers
{
    public class OrcamentosController : RicoControllerBase
    {
        public ActionResult Index(int? mes, int? ano)
        {
            var usuarioId = UsuarioAtualId;
            var hoje = DateTime.Today;
            var mesFiltro = mes ?? hoje.Month;
            var anoFiltro = ano ?? hoje.Year;
            var inicioMes = new DateTime(anoFiltro, mesFiltro, 1);
            var fimMes = inicioMes.AddMonths(1);

            var contaIds = Db.ContasBancarias.Where(c => c.UsuarioId == usuarioId).Select(c => c.Id).ToList();

            var orcamentos = Db.Orcamentos
                .Include(o => o.Categoria)
                .Where(o => o.UsuarioId == usuarioId && o.Mes == mesFiltro && o.Ano == anoFiltro)
                .ToList();

            var model = orcamentos.Select(o =>
            {
                var realizado = Db.Lancamentos
                    .Where(l => contaIds.Contains(l.ContaBancariaOrigemId)
                                && l.CategoriaId == o.CategoriaId
                                && l.Tipo == TipoLancamento.Despesa
                                && l.Data >= inicioMes && l.Data < fimMes)
                    .Sum(l => (decimal?)l.Valor) ?? 0m;

                return new OrcamentoViewModel
                {
                    Id = o.Id,
                    Mes = o.Mes,
                    Ano = o.Ano,
                    ValorPlanejado = o.ValorPlanejado,
                    CategoriaId = o.CategoriaId,
                    CategoriaNome = o.Categoria.Nome,
                    ValorRealizado = realizado,
                    PercentualConsumido = o.ValorPlanejado == 0 ? 0 : realizado / o.ValorPlanejado * 100m
                };
            }).ToList();

            ViewBag.Mes = mesFiltro;
            ViewBag.Ano = anoFiltro;

            return View(model);
        }

        public ActionResult Create()
        {
            return View(MontarViewModel(new OrcamentoViewModel { Mes = DateTime.Today.Month, Ano = DateTime.Today.Year }));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(OrcamentoViewModel model)
        {
            if (!ModelState.IsValid)
                return View(MontarViewModel(model));

            Db.Orcamentos.Add(new Orcamento
            {
                Mes = model.Mes,
                Ano = model.Ano,
                ValorPlanejado = model.ValorPlanejado,
                CategoriaId = model.CategoriaId,
                UsuarioId = UsuarioAtualId
            });
            Db.SaveChanges();

            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var o = Db.Orcamentos.Single(x => x.Id == id && x.UsuarioId == UsuarioAtualId);

            var model = new OrcamentoViewModel
            {
                Id = o.Id,
                Mes = o.Mes,
                Ano = o.Ano,
                ValorPlanejado = o.ValorPlanejado,
                CategoriaId = o.CategoriaId
            };

            return View(MontarViewModel(model));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, OrcamentoViewModel model)
        {
            if (!ModelState.IsValid)
                return View(MontarViewModel(model));

            var o = Db.Orcamentos.Single(x => x.Id == id && x.UsuarioId == UsuarioAtualId);
            o.Mes = model.Mes;
            o.Ano = model.Ano;
            o.ValorPlanejado = model.ValorPlanejado;
            o.CategoriaId = model.CategoriaId;

            Db.SaveChanges();

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var o = Db.Orcamentos.Include(x => x.Categoria).Single(x => x.Id == id && x.UsuarioId == UsuarioAtualId);
            return View(new OrcamentoViewModel { Id = o.Id, CategoriaNome = o.Categoria.Nome, ValorPlanejado = o.ValorPlanejado, Mes = o.Mes, Ano = o.Ano });
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var o = Db.Orcamentos.Single(x => x.Id == id && x.UsuarioId == UsuarioAtualId);
            Db.Orcamentos.Remove(o);
            Db.SaveChanges();

            return RedirectToAction("Index");
        }

        private OrcamentoViewModel MontarViewModel(OrcamentoViewModel model)
        {
            model.Categorias = new SelectList(
                Db.Categorias.Where(c => c.Tipo == TipoCategoria.Despesa).OrderBy(c => c.Nome), "Id", "Nome");
            return model;
        }
    }
}
