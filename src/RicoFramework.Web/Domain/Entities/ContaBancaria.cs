using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using RicoFramework.Web.Domain.Enums;

namespace RicoFramework.Web.Domain.Entities
{
    public class ContaBancaria
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Nome { get; set; }

        public TipoConta Tipo { get; set; }

        [Column(TypeName = "decimal")]
        public decimal SaldoInicial { get; set; }

        public int UsuarioId { get; set; }
        public virtual Usuario Usuario { get; set; }

        public virtual ICollection<Lancamento> LancamentosOrigem { get; set; }
        public virtual ICollection<Lancamento> LancamentosDestino { get; set; }
        public virtual ICollection<RegraRecorrencia> RegrasRecorrencia { get; set; }

        public ContaBancaria()
        {
            LancamentosOrigem = new List<Lancamento>();
            LancamentosDestino = new List<Lancamento>();
            RegrasRecorrencia = new List<RegraRecorrencia>();
        }

        /// <summary>
        /// Saldo atual = saldo inicial + receitas - despesas - transferencias enviadas + transferencias recebidas.
        /// Nao mapeada (calculada em memoria a partir dos lancamentos carregados).
        /// </summary>
        [NotMapped]
        public decimal SaldoAtual
        {
            get
            {
                decimal saldo = SaldoInicial;

                if (LancamentosOrigem != null)
                {
                    saldo += LancamentosOrigem.Where(l => l.Tipo == TipoLancamento.Receita).Sum(l => (decimal?)l.Valor) ?? 0m;
                    saldo -= LancamentosOrigem.Where(l => l.Tipo == TipoLancamento.Despesa).Sum(l => (decimal?)l.Valor) ?? 0m;
                    saldo -= LancamentosOrigem.Where(l => l.Tipo == TipoLancamento.Transferencia).Sum(l => (decimal?)l.Valor) ?? 0m;
                }

                if (LancamentosDestino != null)
                {
                    saldo += LancamentosDestino.Where(l => l.Tipo == TipoLancamento.Transferencia).Sum(l => (decimal?)l.Valor) ?? 0m;
                }

                return saldo;
            }
        }
    }
}
