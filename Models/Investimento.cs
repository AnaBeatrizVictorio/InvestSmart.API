namespace InvestSmart.API.Models;
using InvestSmart.API.Enums;
public class Investimento
{
    public int Id { get; set; }

    public string Nome { get; set; }

    public decimal ValorInicial { get; set; }

    public int TempoMeses { get; set; }

    public TipoInvestimento Tipo { get; set; }

    public decimal ValorFinal { get; set; }
    public decimal Lucro { get; set; }
}