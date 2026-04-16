using InvestSmart.API.Data;
using InvestSmart.API.DTOs;
using InvestSmart.API.Enums;
using InvestSmart.API.Models;
using InvestSmart.API.Services.Interfaces;

namespace InvestSmart.API.Services;

public class InvestimentoService : IInvestimentoService
{
    private readonly AppDbContext _context;

    public InvestimentoService(AppDbContext context)
    {
        _context = context;
    }

    public List<Investimento> GetAll()
    {
        return _context.Investimentos.ToList();
    }

    public Investimento Criar(InvestimentoDTO dto)
    {
        var investimento = Mapear(dto);
        Calcular(investimento);

        _context.Investimentos.Add(investimento);
        _context.SaveChanges();

        return investimento;
    }

    public Investimento Atualizar(int id, InvestimentoDTO dto)
    {
        var item = _context.Investimentos.Find(id);
        if (item == null) return null;

        item.Nome = dto.Nome;
        item.ValorInicial = dto.ValorInicial;
        item.TempoMeses = dto.TempoMeses;
        item.Tipo = dto.Tipo;

        Calcular(item);

        _context.SaveChanges();
        return item;
    }

    public void Deletar(int id)
    {
        var item = _context.Investimentos.Find(id);
        if (item == null) return;

        _context.Investimentos.Remove(item);
        _context.SaveChanges();
    }

    public object Simular(InvestimentoDTO dto)
    {
        var investimento = Mapear(dto);
        Calcular(investimento);

        return new
        {
            investimento.Nome,
            investimento.ValorInicial,
            investimento.TempoMeses,
            investimento.Tipo,
            investimento.ValorFinal,
            investimento.Lucro
        };
    }

    private void Calcular(Investimento investimento)
    {
        decimal taxa = investimento.Tipo switch
        {
            TipoInvestimento.CDB => 0.01m,
            TipoInvestimento.LCI => 0.009m,
            TipoInvestimento.Tesouro => 0.008m,
            TipoInvestimento.Crypto => 0.02m,
            _ => 0.005m
        };

        investimento.ValorFinal = investimento.ValorInicial *
            (decimal)Math.Pow((double)(1 + taxa), investimento.TempoMeses);

        investimento.Lucro = investimento.ValorFinal - investimento.ValorInicial;
    }

    private Investimento Mapear(InvestimentoDTO dto)
    {
        return new Investimento
        {
            Nome = dto.Nome,
            ValorInicial = dto.ValorInicial,
            TempoMeses = dto.TempoMeses,
            Tipo = dto.Tipo
        };
    }
}