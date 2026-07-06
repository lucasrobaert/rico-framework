using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using RicoFramework.Web.Domain.Entities;
using RicoFramework.Web.Models.ViewModels;

namespace RicoFramework.Web.Controllers
{
    public class CategoriasController : RicoControllerBase
    {
        public ActionResult Index()
        {
            var todas = Db.Categorias.ToList();
            var raizes = todas.Where(c => c.CategoriaPaiId == null).OrderBy(c => c.Nome);

            var model = raizes.Select(r => MontarNo(r, todas)).ToList();

            return View(model);
        }

        private CategoriaNoViewModel MontarNo(Categoria categoria, System.Collections.Generic.List<Categoria> todas)
        {
            var no = new CategoriaNoViewModel
            {
                Id = categoria.Id,
                Nome = categoria.Nome,
                Tipo = categoria.Tipo.ToString()
            };

            var filhas = todas.Where(c => c.CategoriaPaiId == categoria.Id).OrderBy(c => c.Nome);
            foreach (var filha in filhas)
                no.Filhas.Add(MontarNo(filha, todas));

            return no;
        }

        public ActionResult Create()
        {
            return View(MontarViewModel(new CategoriaViewModel()));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CategoriaViewModel model)
        {
            if (!ModelState.IsValid)
                return View(MontarViewModel(model));

            Db.Categorias.Add(new Categoria
            {
                Nome = model.Nome,
                Tipo = model.Tipo,
                CategoriaPaiId = model.CategoriaPaiId
            });
            Db.SaveChanges();

            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var categoria = Db.Categorias.Single(c => c.Id == id);

            var model = new CategoriaViewModel
            {
                Id = categoria.Id,
                Nome = categoria.Nome,
                Tipo = categoria.Tipo,
                CategoriaPaiId = categoria.CategoriaPaiId
            };

            return View(MontarViewModel(model, id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, CategoriaViewModel model)
        {
            if (model.CategoriaPaiId == id)
                ModelState.AddModelError("CategoriaPaiId", "Uma categoria nao pode ser pai dela mesma.");

            if (!ModelState.IsValid)
                return View(MontarViewModel(model, id));

            var categoria = Db.Categorias.Single(c => c.Id == id);
            categoria.Nome = model.Nome;
            categoria.Tipo = model.Tipo;
            categoria.CategoriaPaiId = model.CategoriaPaiId;

            Db.SaveChanges();

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var categoria = Db.Categorias
                .Include(c => c.Subcategorias)
                .Include(c => c.Lancamentos)
                .Single(c => c.Id == id);

            if (categoria.Subcategorias.Any() || categoria.Lancamentos.Any())
                ModelState.AddModelError("", "Nao e possivel excluir: categoria possui subcategorias ou lancamentos vinculados.");

            return View(new CategoriaViewModel { Id = categoria.Id, Nome = categoria.Nome, Tipo = categoria.Tipo });
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var categoria = Db.Categorias
                .Include(c => c.Subcategorias)
                .Include(c => c.Lancamentos)
                .Single(c => c.Id == id);

            if (categoria.Subcategorias.Any() || categoria.Lancamentos.Any())
            {
                ModelState.AddModelError("", "Nao e possivel excluir: categoria possui subcategorias ou lancamentos vinculados.");
                return View("Delete", new CategoriaViewModel { Id = categoria.Id, Nome = categoria.Nome, Tipo = categoria.Tipo });
            }

            Db.Categorias.Remove(categoria);
            Db.SaveChanges();

            return RedirectToAction("Index");
        }

        private CategoriaViewModel MontarViewModel(CategoriaViewModel model, int? excluirId = null)
        {
            var query = Db.Categorias.AsQueryable();
            if (excluirId.HasValue)
                query = query.Where(c => c.Id != excluirId.Value);

            model.CategoriasPai = new SelectList(query.OrderBy(c => c.Nome), "Id", "Nome");
            return model;
        }
    }
}
