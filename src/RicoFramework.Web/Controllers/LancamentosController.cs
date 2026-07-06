using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using RicoFramework.Web.Domain.Entities;
using RicoFramework.Web.Domain.Enums;
using RicoFramework.Web.Models.ViewModels;

namespace RicoFramework.Web.Controllers
{
    public class LancamentosController : RicoControllerBase
    {
        public ActionResult Index(int? contaId, int? categoriaId, int? mes, int? ano)
        {
            var usuarioId = UsuarioAtualId;
            var hoje = DateTime.Today;
            var mesFiltro = mes ?? hoje.Month;
            var anoFiltro = ano ?? hoje.Year;
            var inicioMes = new DateTime(anoFiltro, mesFiltro, 1);
            var fimMes = inicioMes.AddMonths(1);

            var contaIds = Db.ContasBancarias.Where(c => c.UsuarioId == usuarioId).Select(c => c.Id).ToList();

            var query = Db.Lancamentos
                .Include(l => l.ContaBancariaOrigem)
                .Include(l => l.Categoria)
                .Where(l => contaIds.Contains(l.ContaBancariaOrigemId) && l.Data >= inicioMes && l.Data < fimMes);

            if (contaId.HasValue)
                query = query.Where(l => l.ContaBancariaOrigemId == contaId.Value);

            if (categoriaId.HasValue)
                query = query.Where(l => l.CategoriaId == categoriaId.Value);

            var model = new LancamentosIndexViewModel
            {
                ContaFiltroId = contaId,
                CategoriaFiltroId = categoriaId,
                MesFiltro = mesFiltro,
                AnoFiltro = anoFiltro,
                Contas = new SelectList(Db.ContasBancarias.Where(c => c.UsuarioId == usuarioId).OrderBy(c => c.Nome), "Id", "Nome"),
                Categorias = new SelectList(Db.Categorias.OrderBy(c => c.Nome), "Id", "Nome")
            };

            foreach (var l in query.OrderByDescending(l => l.Data).ToList())
            {
                model.Lancamentos.Add(new LancamentoListaItemViewModel
                {
                    Id = l.Id,
                    Descricao = l.Descricao,
                    Valor = l.Valor,
                    Data = l.Data,
                    Tipo = l.Tipo.ToString(),
                    Conta = l.ContaBancariaOrigem.Nome,
                    Categoria = l.Categoria.Nome
                });
            }

            return View(model);
        }

        public ActionResult Create()
        {
            return View(MontarViewModel(new LancamentoViewModel()));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(LancamentoViewModel model)
        {
            if (model.Tipo == TipoLancamento.Transferencia && !model.ContaBancariaDestinoId.HasValue)
                ModelState.AddModelError("ContaBancariaDestinoId", "Selecione a conta de destino da transferencia.");

            if (!ModelState.IsValid)
                return View(MontarViewModel(model));

            Db.Lancamentos.Add(new Lancamento
            {
                Descricao = model.Descricao,
                Valor = model.Valor,
                Data = model.Data,
                Tipo = model.Tipo,
                ContaBancariaOrigemId = model.ContaBancariaOrigemId,
                ContaBancariaDestinoId = model.Tipo == TipoLancamento.Transferencia ? model.ContaBancariaDestinoId : null,
                CategoriaId = model.CategoriaId
            });
            Db.SaveChanges();

            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var l = Db.Lancamentos.Single(x => x.Id == id && x.ContaBancariaOrigem.UsuarioId == UsuarioAtualId);

            var model = new LancamentoViewModel
            {
                Id = l.Id,
                Descricao = l.Descricao,
                Valor = l.Valor,
                Data = l.Data,
                Tipo = l.Tipo,
                ContaBancariaOrigemId = l.ContaBancariaOrigemId,
                ContaBancariaDestinoId = l.ContaBancariaDestinoId,
                CategoriaId = l.CategoriaId
            };

            return View(MontarViewModel(model));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, LancamentoViewModel model)
        {
            if (!ModelState.IsValid)
                return View(MontarViewModel(model));

            var l = Db.Lancamentos.Single(x => x.Id == id && x.ContaBancariaOrigem.UsuarioId == UsuarioAtualId);
            l.Descricao = model.Descricao;
            l.Valor = model.Valor;
            l.Data = model.Data;
            l.Tipo = model.Tipo;
            l.ContaBancariaOrigemId = model.ContaBancariaOrigemId;
            l.ContaBancariaDestinoId = model.Tipo == TipoLancamento.Transferencia ? model.ContaBancariaDestinoId : null;
            l.CategoriaId = model.CategoriaId;

            Db.SaveChanges();

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var l = Db.Lancamentos
                .Include(x => x.Categoria)
                .Single(x => x.Id == id && x.ContaBancariaOrigem.UsuarioId == UsuarioAtualId);

            return View(new LancamentoListaItemViewModel
            {
                Id = l.Id,
                Descricao = l.Descricao,
                Valor = l.Valor,
                Data = l.Data,
                Tipo = l.Tipo.ToString(),
                Categoria = l.Categoria.Nome
            });
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var l = Db.Lancamentos.Single(x => x.Id == id && x.ContaBancariaOrigem.UsuarioId == UsuarioAtualId);
            Db.Lancamentos.Remove(l);
            Db.SaveChanges();

            return RedirectToAction("Index");
        }

        private LancamentoViewModel MontarViewModel(LancamentoViewModel model)
        {
            var usuarioId = UsuarioAtualId;
            model.Contas = new SelectList(Db.ContasBancarias.Where(c => c.UsuarioId == usuarioId).OrderBy(c => c.Nome), "Id", "Nome");
            model.Categorias = new SelectList(Db.Categorias.OrderBy(c => c.Nome), "Id", "Nome");
            return model;
        }
    }
}
