using Microsoft.AspNetCore.Mvc;
using InvestSmart.API.Data;
using InvestSmart.API.Models;
using InvestSmart.API.Enums;
using InvestSmart.API.DTOs;

namespace InvestSmart.API.Controllers;

[ApiController]
[Route("[controller]")]
public class InvestimentosController : ControllerBase
{
    private readonly AppDbContext _context;

    public InvestimentosController(AppDbContext context)
    {
        _context = context;
    }

    // GET
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_context.Investimentos.ToList());
    }

    // POST 
    [HttpPost]
    public IActionResult Create(InvestimentoDTO dto)
    {
        decimal taxa = dto.Tipo switch
        {
            TipoInvestimento.CDB => 0.01m,
            TipoInvestimento.LCI => 0.009m,
            TipoInvestimento.Tesouro => 0.008m,
            TipoInvestimento.Crypto => 0.02m,
            _ => 0.005m
        };

        var investimento = new Investimento
        {
            Nome = dto.Nome,
            ValorInicial = dto.ValorInicial,
            TempoMeses = dto.TempoMeses,
            Tipo = dto.Tipo
        };

        investimento.ValorFinal = investimento.ValorInicial *
            (decimal)Math.Pow((double)(1 + taxa), investimento.TempoMeses);

        investimento.Lucro = investimento.ValorFinal - investimento.ValorInicial;

        _context.Investimentos.Add(investimento);
        _context.SaveChanges();

        return Ok(investimento);
    }

    //  PUT 
    [HttpPut("{id}")]
    public IActionResult Update(int id, InvestimentoDTO dto)
    {
        var item = _context.Investimentos.Find(id);

        if (item == null)
            return NotFound();

        decimal taxa = dto.Tipo switch
        {
            TipoInvestimento.CDB => 0.01m,
            TipoInvestimento.LCI => 0.009m,
            TipoInvestimento.Tesouro => 0.008m,
            TipoInvestimento.Crypto => 0.02m,
            _ => 0.005m
        };

        item.Nome = dto.Nome;
        item.ValorInicial = dto.ValorInicial;
        item.TempoMeses = dto.TempoMeses;
        item.Tipo = dto.Tipo;

        item.ValorFinal = item.ValorInicial *
            (decimal)Math.Pow((double)(1 + taxa), item.TempoMeses);

        item.Lucro = item.ValorFinal - item.ValorInicial;

        _context.SaveChanges();

        return Ok(item);
    }

    //  DELETE
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var item = _context.Investimentos.Find(id);

        if (item == null)
            return NotFound();

        _context.Investimentos.Remove(item);
        _context.SaveChanges();

        return NoContent();
    }

    // SIMULAÇÃO 
    [HttpPost("simular")]
    public IActionResult Simular(InvestimentoDTO dto)
    {
        decimal taxa = dto.Tipo switch
        {
            TipoInvestimento.CDB => 0.01m,
            TipoInvestimento.LCI => 0.009m,
            TipoInvestimento.Tesouro => 0.008m,
            TipoInvestimento.Crypto => 0.02m,
            _ => 0.005m
        };

        var valorFinal = dto.ValorInicial *
            (decimal)Math.Pow((double)(1 + taxa), dto.TempoMeses);

        var lucro = valorFinal - dto.ValorInicial;

        return Ok(new
        {
            dto.Nome,
            dto.ValorInicial,
            dto.TempoMeses,
            dto.Tipo,
            ValorFinal = valorFinal,
            Lucro = lucro
        });
    }
}