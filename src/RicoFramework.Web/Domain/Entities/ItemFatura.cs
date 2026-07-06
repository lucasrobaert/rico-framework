using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RicoFramework.Web.Domain.Entities
{
    public class ItemFatura
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Descricao { get; set; }

        [Column(TypeName = "decimal")]
        public decimal Valor { get; set; }

        public DateTime DataCompra { get; set; }

        /// <summary>Agrupa parcelas da mesma compra (1a parcela, 2a parcela...).</summary>
        public Guid CompraId { get; set; }

        public int NumeroParcela { get; set; }
        public int TotalParcelas { get; set; }

        public int FaturaId { get; set; }
        public virtual Fatura Fatura { get; set; }

        public int CategoriaId { get; set; }
        public virtual Categoria Categoria { get; set; }
    }
}
