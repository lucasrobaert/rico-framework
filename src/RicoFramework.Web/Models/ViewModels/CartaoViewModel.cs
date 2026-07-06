using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RicoFramework.Web.Models.ViewModels
{
    public class CartaoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome do cartao.")]
        [StringLength(120)]
        [Display(Name = "Nome")]
        public string Nome { get; set; }

        [Display(Name = "Limite")]
        public decimal Limite { get; set; }

        [Range(1, 31)]
        [Display(Name = "Dia de fechamento")]
        public int DiaFechamento { get; set; }

        [Range(1, 31)]
        [Display(Name = "Dia de vencimento")]
        public int DiaVencimento { get; set; }
    }

    public class CartaoDetalheViewModel
    {
        public CartaoViewModel Cartao { get; set; }
        public List<FaturaResumoViewModel> Faturas { get; set; }

        public CartaoDetalheViewModel()
        {
            Faturas = new List<FaturaResumoViewModel>();
        }
    }

    public class FaturaResumoViewModel
    {
        public int Id { get; set; }
        public int MesReferencia { get; set; }
        public int AnoReferencia { get; set; }
        public string Status { get; set; }
        public decimal ValorTotal { get; set; }
    }

    public class FaturaDetalheViewModel
    {
        public int Id { get; set; }
        public string CartaoNome { get; set; }
        public int MesReferencia { get; set; }
        public int AnoReferencia { get; set; }
        public string Status { get; set; }
        public decimal ValorTotal { get; set; }
        public List<ItemFaturaViewModel> Itens { get; set; }

        public FaturaDetalheViewModel()
        {
            Itens = new List<ItemFaturaViewModel>();
        }
    }

    public class ItemFaturaViewModel
    {
        public int Id { get; set; }
        public string Descricao { get; set; }
        public decimal Valor { get; set; }
        public string Categoria { get; set; }
        public int NumeroParcela { get; set; }
        public int TotalParcelas { get; set; }
    }
}
