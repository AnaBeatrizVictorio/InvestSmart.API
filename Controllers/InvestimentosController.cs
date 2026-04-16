using Microsoft.AspNetCore.Mvc;
using InvestSmart.API.DTOs;
using InvestSmart.API.Services.Interfaces;

namespace InvestSmart.API.Controllers;

[ApiController]
[Route("[controller]")]
public class InvestimentosController : ControllerBase
{
    private readonly IInvestimentoService _service;

    public InvestimentosController(IInvestimentoService service)
    {
        _service = service;
    }

    // GET
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_service.GetAll());
    }

    // POST 
    [HttpPost]
    public IActionResult Create(InvestimentoDTO dto)
    {
        var result = _service.Criar(dto);
        return Ok(result);
    }

    // PUT 
    [HttpPut("{id}")]
    public IActionResult Update(int id, InvestimentoDTO dto)
    {
        var result = _service.Atualizar(id, dto);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    // DELETE
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _service.Deletar(id);
        return NoContent();
    }

    // SIMULAÇÃO 
    [HttpPost("simular")]
    public IActionResult Simular(InvestimentoDTO dto)
    {
        return Ok(_service.Simular(dto));
    }
}