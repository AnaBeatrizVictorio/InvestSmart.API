using InvestSmart.API.DTOs;
using InvestSmart.API.Models;

namespace InvestSmart.API.Services.Interfaces;

public interface IInvestimentoService
{
    List<Investimento> GetAll();
    Investimento Criar(InvestimentoDTO dto);
    Investimento Atualizar(int id, InvestimentoDTO dto);
    void Deletar(int id);
    object Simular(InvestimentoDTO dto);
}