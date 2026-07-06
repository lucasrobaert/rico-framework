using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RicoFramework.Web.Domain.Enums;

namespace RicoFramework.Web.Domain.Entities
{
    public class Lancamento
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Descricao { get; set; }

        [Column(TypeName = "decimal")]
        public decimal Valor { get; set; }

        public DateTime Data { get; set; }

        public TipoLancamento Tipo { get; set; }

        public int ContaBancariaOrigemId { get; set; }
        public virtual ContaBancaria ContaBancariaOrigem { get; set; }

        /// <summary>Usada somente quando Tipo = Transferencia.</summary>
        public int? ContaBancariaDestinoId { get; set; }
        public virtual ContaBancaria ContaBancariaDestino { get; set; }

        public int CategoriaId { get; set; }
        public virtual Categoria Categoria { get; set; }

        public int? RegraRecorrenciaId { get; set; }
        public virtual RegraRecorrencia RegraRecorrencia { get; set; }
    }
}
