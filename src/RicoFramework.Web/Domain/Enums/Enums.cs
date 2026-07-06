namespace RicoFramework.Web.Domain.Enums
{
    public enum TipoConta
    {
        Corrente = 0,
        Poupanca = 1,
        Investimento = 2
    }

    public enum TipoLancamento
    {
        Receita = 0,
        Despesa = 1,
        Transferencia = 2
    }

    public enum StatusFatura
    {
        Aberta = 0,
        Fechada = 1,
        Paga = 2
    }

    public enum TipoCategoria
    {
        Receita = 0,
        Despesa = 1
    }

    public enum FrequenciaRecorrencia
    {
        Semanal = 0,
        Mensal = 1,
        Anual = 2
    }
}
