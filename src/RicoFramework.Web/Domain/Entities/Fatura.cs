using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using RicoFramework.Web.Domain.Enums;

namespace RicoFramework.Web.Domain.Entities
{
    public class Fatura
    {
        public int Id { get; set; }

        public int MesReferencia { get; set; }
        public int AnoReferencia { get; set; }

        public DateTime DataFechamento { get; set; }
        public DateTime DataVencimento { get; set; }

        public StatusFatura Status { get; set; }

        public int CartaoCreditoId { get; set; }
        public virtual CartaoCredito CartaoCredito { get; set; }

        public virtual ICollection<ItemFatura> Itens { get; set; }

        public Fatura()
        {
            Itens = new List<ItemFatura>();
        }

        [NotMapped]
        public decimal ValorTotal
        {
            get { return Itens == null ? 0m : Itens.Sum(i => i.Valor); }
        }
    }
}
