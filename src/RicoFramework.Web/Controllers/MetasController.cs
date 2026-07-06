using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using RicoFramework.Web.Domain.Entities;
using RicoFramework.Web.Models.ViewModels;

namespace RicoFramework.Web.Controllers
{
    public class MetasController : RicoControllerBase
    {
        public ActionResult Index()
        {
            var metas = Db.MetasFinanceiras
                .Include(m => m.Aportes)
                .Where(m => m.UsuarioId == UsuarioAtualId)
                .ToList()
                .Select(m => new MetaViewModel
                {
                    Id = m.Id,
                    Nome = m.Nome,
                    ValorAlvo = m.ValorAlvo,
                    Prazo = m.Prazo,
                    ValorAtual = m.ValorAtual,
                    PercentualAtingido = m.PercentualAtingido
                });

            return View(metas.ToList());
        }

        public ActionResult Details(int id)
        {
            var meta = Db.MetasFinanceiras
                .Include(m => m.Aportes)
                .Single(m => m.Id == id && m.UsuarioId == UsuarioAtualId);

            var model = new MetaDetalheViewModel
            {
                Meta = new MetaViewModel
                {
                    Id = meta.Id,
                    Nome = meta.Nome,
                    ValorAlvo = meta.ValorAlvo,
                    Prazo = meta.Prazo,
                    ValorAtual = meta.ValorAtual,
                    PercentualAtingido = meta.PercentualAtingido
                },
                NovoAporte = new AporteViewModel { MetaFinanceiraId = meta.Id }
            };

            foreach (var aporte in meta.Aportes.OrderByDescending(a => a.Data))
            {
                model.Aportes.Add(new AporteViewModel
                {
                    Id = aporte.Id,
                    MetaFinanceiraId = meta.Id,
                    Data = aporte.Data,
                    Valor = aporte.Valor
                });
            }

            return View(model);
        }

        public ActionResult Create()
        {
            return View(new MetaViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MetaViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            Db.MetasFinanceiras.Add(new MetaFinanceira
            {
                Nome = model.Nome,
                ValorAlvo = model.ValorAlvo,
                Prazo = model.Prazo,
                UsuarioId = UsuarioAtualId
            });
            Db.SaveChanges();

            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var meta = Db.MetasFinanceiras.Single(m => m.Id == id && m.UsuarioId == UsuarioAtualId);

            return View(new MetaViewModel
            {
                Id = meta.Id,
                Nome = meta.Nome,
                ValorAlvo = meta.ValorAlvo,
                Prazo = meta.Prazo
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MetaViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var meta = Db.MetasFinanceiras.Single(m => m.Id == id && m.UsuarioId == UsuarioAtualId);
            meta.Nome = model.Nome;
            meta.ValorAlvo = model.ValorAlvo;
            meta.Prazo = model.Prazo;

            Db.SaveChanges();

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var meta = Db.MetasFinanceiras.Single(m => m.Id == id && m.UsuarioId == UsuarioAtualId);
            return View(new MetaViewModel { Id = meta.Id, Nome = meta.Nome });
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var meta = Db.MetasFinanceiras.Single(m => m.Id == id && m.UsuarioId == UsuarioAtualId);
            Db.MetasFinanceiras.Remove(meta);
            Db.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AdicionarAporte(AporteViewModel model)
        {
            var meta = Db.MetasFinanceiras.Single(m => m.Id == model.MetaFinanceiraId && m.UsuarioId == UsuarioAtualId);

            if (ModelState.IsValid)
            {
                Db.AportesMeta.Add(new AporteMeta
                {
                    MetaFinanceiraId = meta.Id,
                    Data = model.Data,
                    Valor = model.Valor
                });
                Db.SaveChanges();
            }

            return RedirectToAction("Details", new { id = meta.Id });
        }
    }
}
