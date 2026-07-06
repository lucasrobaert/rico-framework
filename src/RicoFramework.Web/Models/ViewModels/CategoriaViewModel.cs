using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using RicoFramework.Web.Domain.Enums;

namespace RicoFramework.Web.Models.ViewModels
{
    public class CategoriaViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome da categoria.")]
        [StringLength(100)]
        [Display(Name = "Nome")]
        public string Nome { get; set; }

        [Display(Name = "Tipo")]
        public TipoCategoria Tipo { get; set; }

        [Display(Name = "Categoria pai")]
        public int? CategoriaPaiId { get; set; }

        public IEnumerable<SelectListItem> CategoriasPai { get; set; }

        public CategoriaViewModel()
        {
            CategoriasPai = new List<SelectListItem>();
        }
    }

    public class CategoriaNoViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Tipo { get; set; }
        public List<CategoriaNoViewModel> Filhas { get; set; }

        public CategoriaNoViewModel()
        {
            Filhas = new List<CategoriaNoViewModel>();
        }
    }
}
