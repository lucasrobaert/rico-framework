using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using RicoFramework.Web.Domain.Entities;
using RicoFramework.Web.Domain.Enums;
using RicoFramework.Web.Models.ViewModels;

namespace RicoFramework.Web.Controllers
{
    public class CartoesController : RicoControllerBase
    {
        public ActionResult Index()
        {
            var usuarioId = UsuarioAtualId;

            var cartoes = Db.CartoesCredito
                .Where(c => c.UsuarioId == usuarioId)
                .Select(c => new CartaoViewModel
                {
                    Id = c.Id,
                    Nome = c.Nome,
                    Limite = c.Limite,
                    DiaFechamento = c.DiaFechamento,
                    DiaVencimento = c.DiaVencimento
                })
                .ToList();

            return View(cartoes);
        }

        public ActionResult Create()
        {
            return View(new CartaoViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CartaoViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            Db.CartoesCredito.Add(new CartaoCredito
            {
                Nome = model.Nome,
                Limite = model.Limite,
                DiaFechamento = model.DiaFechamento,
                DiaVencimento = model.DiaVencimento,
                UsuarioId = UsuarioAtualId
            });
            Db.SaveChanges();

            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var cartao = Db.CartoesCredito.Single(c => c.Id == id && c.UsuarioId == UsuarioAtualId);

            return View(new CartaoViewModel
            {
                Id = cartao.Id,
                Nome = cartao.Nome,
                Limite = cartao.Limite,
                DiaFechamento = cartao.DiaFechamento,
                DiaVencimento = cartao.DiaVencimento
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, CartaoViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var cartao = Db.CartoesCredito.Single(c => c.Id == id && c.UsuarioId == UsuarioAtualId);
            cartao.Nome = model.Nome;
            cartao.Limite = model.Limite;
            cartao.DiaFechamento = model.DiaFechamento;
            cartao.DiaVencimento = model.DiaVencimento;

            Db.SaveChanges();

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var cartao = Db.CartoesCredito.Single(c => c.Id == id && c.UsuarioId == UsuarioAtualId);
            return View(new CartaoViewModel { Id = cartao.Id, Nome = cartao.Nome });
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var cartao = Db.CartoesCredito.Single(c => c.Id == id && c.UsuarioId == UsuarioAtualId);
            Db.CartoesCredito.Remove(cartao);
            Db.SaveChanges();

            return RedirectToAction("Index");
        }

        public ActionResult Details(int id)
        {
            var cartao = Db.CartoesCredito
                .Include(c => c.Faturas)
                .Single(c => c.Id == id && c.UsuarioId == UsuarioAtualId);

            var model = new CartaoDetalheViewModel
            {
                Cartao = new CartaoViewModel
                {
                    Id = cartao.Id,
                    Nome = cartao.Nome,
                    Limite = cartao.Limite,
                    DiaFechamento = cartao.DiaFechamento,
                    DiaVencimento = cartao.DiaVencimento
                }
            };

            foreach (var fatura in cartao.Faturas.OrderByDescending(f => f.AnoReferencia).ThenByDescending(f => f.MesReferencia))
            {
                Db.Entry(fatura).Collection(f => f.Itens).Load();

                model.Faturas.Add(new FaturaResumoViewModel
                {
                    Id = fatura.Id,
                    MesReferencia = fatura.MesReferencia,
                    AnoReferencia = fatura.AnoReferencia,
                    Status = fatura.Status.ToString(),
                    ValorTotal = fatura.ValorTotal
                });
            }

            return View(model);
        }

        public ActionResult FaturaDetalhe(int id)
        {
            var fatura = Db.Faturas
                .Include(f => f.CartaoCredito)
                .Include(f => f.Itens.Select(i => i.Categoria))
                .Single(f => f.Id == id && f.CartaoCredito.UsuarioId == UsuarioAtualId);

            var model = new FaturaDetalheViewModel
            {
                Id = fatura.Id,
                CartaoNome = fatura.CartaoCredito.Nome,
                MesReferencia = fatura.MesReferencia,
                AnoReferencia = fatura.AnoReferencia,
                Status = fatura.Status.ToString(),
                ValorTotal = fatura.ValorTotal
            };

            foreach (var item in fatura.Itens.OrderBy(i => i.DataCompra))
            {
                model.Itens.Add(new ItemFaturaViewModel
                {
                    Id = item.Id,
                    Descricao = item.Descricao,
                    Valor = item.Valor,
                    Categoria = item.Categoria.Nome,
                    NumeroParcela = item.NumeroParcela,
                    TotalParcelas = item.TotalParcelas
                });
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult FecharFatura(int id)
        {
            var fatura = Db.Faturas.Single(f => f.Id == id && f.CartaoCredito.UsuarioId == UsuarioAtualId);
            fatura.Status = StatusFatura.Fechada;
            Db.SaveChanges();

            return RedirectToAction("FaturaDetalhe", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MarcarFaturaPaga(int id)
        {
            var fatura = Db.Faturas.Single(f => f.Id == id && f.CartaoCredito.UsuarioId == UsuarioAtualId);
            fatura.Status = StatusFatura.Paga;
            Db.SaveChanges();

            return RedirectToAction("FaturaDetalhe", new { id });
        }
    }
}
