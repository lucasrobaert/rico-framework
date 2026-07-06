using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using RicoFramework.Web.Domain.Entities;
using RicoFramework.Web.Models.ViewModels;

namespace RicoFramework.Web.Controllers
{
    public class ContasController : RicoControllerBase
    {
        public ActionResult Index()
        {
            var usuarioId = UsuarioAtualId;

            var contas = Db.ContasBancarias
                .Include(c => c.LancamentosOrigem)
                .Include(c => c.LancamentosDestino)
                .Where(c => c.UsuarioId == usuarioId)
                .ToList()
                .Select(c => new ContaViewModel
                {
                    Id = c.Id,
                    Nome = c.Nome,
                    Tipo = c.Tipo,
                    SaldoInicial = c.SaldoInicial,
                    SaldoAtual = c.SaldoAtual
                });

            return View(contas.ToList());
        }

        public ActionResult Create()
        {
            return View(new ContaViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ContaViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var conta = new ContaBancaria
            {
                Nome = model.Nome,
                Tipo = model.Tipo,
                SaldoInicial = model.SaldoInicial,
                UsuarioId = UsuarioAtualId
            };

            Db.ContasBancarias.Add(conta);
            Db.SaveChanges();

            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var conta = Db.ContasBancarias.Single(c => c.Id == id && c.UsuarioId == UsuarioAtualId);

            return View(new ContaViewModel
            {
                Id = conta.Id,
                Nome = conta.Nome,
                Tipo = conta.Tipo,
                SaldoInicial = conta.SaldoInicial
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, ContaViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var conta = Db.ContasBancarias.Single(c => c.Id == id && c.UsuarioId == UsuarioAtualId);
            conta.Nome = model.Nome;
            conta.Tipo = model.Tipo;
            conta.SaldoInicial = model.SaldoInicial;

            Db.SaveChanges();

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var conta = Db.ContasBancarias.Single(c => c.Id == id && c.UsuarioId == UsuarioAtualId);

            return View(new ContaViewModel { Id = conta.Id, Nome = conta.Nome, Tipo = conta.Tipo });
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var conta = Db.ContasBancarias.Single(c => c.Id == id && c.UsuarioId == UsuarioAtualId);
            Db.ContasBancarias.Remove(conta);
            Db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
