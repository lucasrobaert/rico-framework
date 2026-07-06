using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using RicoFramework.Web.Domain.Enums;

namespace RicoFramework.Web.Models.ViewModels
{
    public class LancamentoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe uma descricao.")]
        [StringLength(200)]
        [Display(Name = "Descricao")]
        public string Descricao { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Informe um valor maior que zero.")]
        [Display(Name = "Valor")]
        public decimal Valor { get; set; }

        [Display(Name = "Data")]
        [DataType(DataType.Date)]
        public DateTime Data { get; set; }

        [Display(Name = "Tipo")]
        public TipoLancamento Tipo { get; set; }

        [Required(ErrorMessage = "Selecione a conta de origem.")]
        [Display(Name = "Conta")]
        public int ContaBancariaOrigemId { get; set; }

        [Display(Name = "Conta de destino")]
        public int? ContaBancariaDestinoId { get; set; }

        [Required(ErrorMessage = "Selecione uma categoria.")]
        [Display(Name = "Categoria")]
        public int CategoriaId { get; set; }

        public IEnumerable<SelectListItem> Contas { get; set; }
        public IEnumerable<SelectListItem> Categorias { get; set; }

        public LancamentoViewModel()
        {
            Data = DateTime.Today;
            Contas = new List<SelectListItem>();
            Categorias = new List<SelectListItem>();
        }
    }

    public class LancamentoListaItemViewModel
    {
        public int Id { get; set; }
        public string Descricao { get; set; }
        public decimal Valor { get; set; }
        public DateTime Data { get; set; }
        public string Tipo { get; set; }
        public string Conta { get; set; }
        public string Categoria { get; set; }
    }

    public class LancamentosIndexViewModel
    {
        public List<LancamentoListaItemViewModel> Lancamentos { get; set; }
        public IEnumerable<SelectListItem> Contas { get; set; }
        public IEnumerable<SelectListItem> Categorias { get; set; }
        public int? ContaFiltroId { get; set; }
        public int? CategoriaFiltroId { get; set; }
        public int MesFiltro { get; set; }
        public int AnoFiltro { get; set; }

        public LancamentosIndexViewModel()
        {
            Lancamentos = new List<LancamentoListaItemViewModel>();
            Contas = new List<SelectListItem>();
            Categorias = new List<SelectListItem>();
        }
    }
}
