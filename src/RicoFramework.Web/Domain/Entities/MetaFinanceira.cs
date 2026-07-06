using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace RicoFramework.Web.Domain.Entities
{
    public class MetaFinanceira
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Nome { get; set; }

        [Column(TypeName = "decimal")]
        public decimal ValorAlvo { get; set; }

        public DateTime Prazo { get; set; }

        public int UsuarioId { get; set; }
        public virtual Usuario Usuario { get; set; }

        public virtual ICollection<AporteMeta> Aportes { get; set; }

        public MetaFinanceira()
        {
            Aportes = new List<AporteMeta>();
        }

        [NotMapped]
        public decimal ValorAtual
        {
            get { return Aportes == null ? 0m : Aportes.Sum(a => a.Valor); }
        }

        [NotMapped]
        public decimal PercentualAtingido
        {
            get { return ValorAlvo == 0 ? 0 : ValorAtual / ValorAlvo * 100m; }
        }
    }
}
