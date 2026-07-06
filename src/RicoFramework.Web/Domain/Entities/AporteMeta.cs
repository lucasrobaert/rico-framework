using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace RicoFramework.Web.Domain.Entities
{
    public class AporteMeta
    {
        public int Id { get; set; }

        public DateTime Data { get; set; }

        [Column(TypeName = "decimal")]
        public decimal Valor { get; set; }

        public int MetaFinanceiraId { get; set; }
        public virtual MetaFinanceira MetaFinanceira { get; set; }
    }
}
