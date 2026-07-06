using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RicoFramework.Web.Domain.Entities
{
    public class CartaoCredito
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Nome { get; set; }

        [Column(TypeName = "decimal")]
        public decimal Limite { get; set; }

        [Range(1, 31)]
        public int DiaFechamento { get; set; }

        [Range(1, 31)]
        public int DiaVencimento { get; set; }

        public int UsuarioId { get; set; }
        public virtual Usuario Usuario { get; set; }

        public virtual ICollection<Fatura> Faturas { get; set; }

        public CartaoCredito()
        {
            Faturas = new List<Fatura>();
        }
    }
}
