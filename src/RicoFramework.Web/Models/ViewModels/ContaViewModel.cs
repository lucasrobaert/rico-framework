using System.ComponentModel.DataAnnotations;
using RicoFramework.Web.Domain.Enums;

namespace RicoFramework.Web.Models.ViewModels
{
    public class ContaViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome da conta.")]
        [StringLength(120)]
        [Display(Name = "Nome")]
        public string Nome { get; set; }

        [Display(Name = "Tipo")]
        public TipoConta Tipo { get; set; }

        [Display(Name = "Saldo inicial")]
        public decimal SaldoInicial { get; set; }

        [Display(Name = "Saldo atual")]
        public decimal SaldoAtual { get; set; }
    }
}
