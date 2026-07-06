using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace RicoFramework.Web.Models.ViewModels
{
    public class OrcamentoViewModel
    {
        public int Id { get; set; }

        [Range(1, 12)]
        [Display(Name = "Mes")]
        public int Mes { get; set; }

        [Range(2000, 2100)]
        [Display(Name = "Ano")]
        public int Ano { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Informe um valor maior que zero.")]
        [Display(Name = "Valor planejado")]
        public decimal ValorPlanejado { get; set; }

        [Required(ErrorMessage = "Selecione uma categoria.")]
        [Display(Name = "Categoria")]
        public int CategoriaId { get; set; }

        public IEnumerable<SelectListItem> Categorias { get; set; }

        public decimal ValorRealizado { get; set; }
        public decimal PercentualConsumido { get; set; }
        public string CategoriaNome { get; set; }

        public OrcamentoViewModel()
        {
            Categorias = new List<SelectListItem>();
        }
    }
}
