using Sprint3.DTOs;
using Sprint3.Models;
using Sprint3.Repositories.Interface;

namespace Sprint3.Services;

public class SalaService : ISalaService
{
    private readonly ISalaRepository _salaRepository;

    public SalaService(ISalaRepository salaRepository)
    {
        _salaRepository = salaRepository;
    }

    public async Task<Sala> BuscarSalaPorId(int idSala)
    {
        return await _salaRepository.BuscarSalaPorId(idSala);
    }

    public async Task<List<Sala>> BuscarSalas()
    {
        return await _salaRepository.BuscarSalas();
    }
    public async Task Adicionar(Sala sala)
    {
        await _salaRepository.Adicionar(sala);
    }
    public async Task AtualizarSala(Sala sala)
    {
        await _salaRepository.AtualizarSala(sala);
    }

    public async Task ExcluirSala(int idSala)
    {
        await _salaRepository.ExcluirSala(idSala);
    }
}

