using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RicoFramework.Web.Domain.Entities
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Nome { get; set; }

        [Required, StringLength(256)]
        public string Email { get; set; }

        public DateTime DataCadastro { get; set; }

        // Vinculo opcional com AspNetUsers (Identity). Guardado como string (Id do IdentityUser).
        public string ApplicationUserId { get; set; }

        public virtual ICollection<ContaBancaria> Contas { get; set; }
        public virtual ICollection<CartaoCredito> Cartoes { get; set; }
        public virtual ICollection<MetaFinanceira> Metas { get; set; }
        public virtual ICollection<Orcamento> Orcamentos { get; set; }

        public Usuario()
        {
            DataCadastro = DateTime.UtcNow;
            Contas = new List<ContaBancaria>();
            Cartoes = new List<CartaoCredito>();
            Metas = new List<MetaFinanceira>();
            Orcamentos = new List<Orcamento>();
        }
    }
}
