using InvestSmart.API.Enums;

namespace InvestSmart.API.DTOs;

public class InvestimentoDTO
{
    public string Nome { get; set; }

    public decimal ValorInicial { get; set; }

    public int TempoMeses { get; set; }

    public TipoInvestimento Tipo { get; set; }
}