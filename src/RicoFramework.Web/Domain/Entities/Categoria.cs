using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using RicoFramework.Web.Domain.Enums;

namespace RicoFramework.Web.Domain.Entities
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nome { get; set; }

        public TipoCategoria Tipo { get; set; }

        public int? CategoriaPaiId { get; set; }
        public virtual Categoria CategoriaPai { get; set; }

        public virtual ICollection<Categoria> Subcategorias { get; set; }
        public virtual ICollection<Lancamento> Lancamentos { get; set; }
        public virtual ICollection<ItemFatura> ItensFatura { get; set; }
        public virtual ICollection<Orcamento> Orcamentos { get; set; }

        public Categoria()
        {
            Subcategorias = new List<Categoria>();
            Lancamentos = new List<Lancamento>();
            ItensFatura = new List<ItemFatura>();
            Orcamentos = new List<Orcamento>();
        }
    }
}
