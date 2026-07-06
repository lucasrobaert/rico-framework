using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RicoFramework.Web.Models.ViewModels
{
    public class MetaViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome da meta.")]
        [StringLength(150)]
        [Display(Name = "Nome")]
        public string Nome { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Informe um valor maior que zero.")]
        [Display(Name = "Valor alvo")]
        public decimal ValorAlvo { get; set; }

        [Display(Name = "Prazo")]
        [DataType(DataType.Date)]
        public DateTime Prazo { get; set; }

        public decimal ValorAtual { get; set; }
        public decimal PercentualAtingido { get; set; }
    }

    public class MetaDetalheViewModel
    {
        public MetaViewModel Meta { get; set; }
        public List<AporteViewModel> Aportes { get; set; }
        public AporteViewModel NovoAporte { get; set; }

        public MetaDetalheViewModel()
        {
            Aportes = new List<AporteViewModel>();
            NovoAporte = new AporteViewModel();
        }
    }

    public class AporteViewModel
    {
        public int Id { get; set; }
        public int MetaFinanceiraId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Data")]
        public DateTime Data { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Informe um valor maior que zero.")]
        [Display(Name = "Valor")]
        public decimal Valor { get; set; }

        public AporteViewModel()
        {
            Data = DateTime.Today;
        }
    }
}
