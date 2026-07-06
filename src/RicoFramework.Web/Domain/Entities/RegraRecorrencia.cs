using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RicoFramework.Web.Domain.Enums;

namespace RicoFramework.Web.Domain.Entities
{
    public class RegraRecorrencia
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Descricao { get; set; }

        [Column(TypeName = "decimal")]
        public decimal Valor { get; set; }

        public FrequenciaRecorrencia Frequencia { get; set; }

        public DateTime DataInicio { get; set; }
        public DateTime? DataFim { get; set; }

        public int ContaBancariaId { get; set; }
        public virtual ContaBancaria ContaBancaria { get; set; }

        public int CategoriaId { get; set; }
        public virtual Categoria Categoria { get; set; }

        public virtual ICollection<Lancamento> Lancamentos { get; set; }

        public RegraRecorrencia()
        {
            Lancamentos = new List<Lancamento>();
        }
    }
}
