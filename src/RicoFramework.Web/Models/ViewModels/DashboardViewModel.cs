using System.Collections.Generic;

namespace RicoFramework.Web.Models.ViewModels
{
    public class DashboardViewModel
    {
        public decimal SaldoConsolidado { get; set; }
        public decimal ReceitasMes { get; set; }
        public decimal DespesasMes { get; set; }

        public List<ContaResumoViewModel> Contas { get; set; }
        public List<GastoPorCategoriaViewModel> GastosPorCategoria { get; set; }
        public List<OrcamentoResumoViewModel> OrcamentosDoMes { get; set; }

        public DashboardViewModel()
        {
            Contas = new List<ContaResumoViewModel>();
            GastosPorCategoria = new List<GastoPorCategoriaViewModel>();
            OrcamentosDoMes = new List<OrcamentoResumoViewModel>();
        }
    }

    public class ContaResumoViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Tipo { get; set; }
        public decimal SaldoAtual { get; set; }
    }

    public class GastoPorCategoriaViewModel
    {
        public string Categoria { get; set; }
        public decimal Total { get; set; }
    }

    public class OrcamentoResumoViewModel
    {
        public int Id { get; set; }
        public string Categoria { get; set; }
        public decimal ValorPlanejado { get; set; }
        public decimal ValorRealizado { get; set; }
        public decimal PercentualConsumido { get; set; }
    }
}
