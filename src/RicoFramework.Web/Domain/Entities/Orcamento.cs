using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using RicoFramework.Web.Domain.Enums;

namespace RicoFramework.Web.Domain.Entities
{
    public class Orcamento
    {
        public int Id { get; set; }

        public int Mes { get; set; }
        public int Ano { get; set; }

        [Column(TypeName = "decimal")]
        public decimal ValorPlanejado { get; set; }

        public int UsuarioId { get; set; }
        public virtual Usuario Usuario { get; set; }

        public int CategoriaId { get; set; }
        public virtual Categoria Categoria { get; set; }

        /// <summary>
        /// Soma dos lancamentos de despesa da categoria (e subcategorias) no mes/ano de referencia,
        /// entre as contas do usuario. Calculada pelo controller/servico, nao mapeada no EF.
        /// </summary>
        [NotMapped]
        public decimal ValorRealizado { get; set; }

        [NotMapped]
        public decimal PercentualConsumido
        {
            get { return ValorPlanejado == 0 ? 0 : ValorRealizado / ValorPlanejado * 100m; }
        }
    }
}
