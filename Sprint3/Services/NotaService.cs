using Sprint3.DTOs;
using Sprint3.Models;
using Sprint3.Repositories.Interface;

namespace Sprint3.Services;

public class NotaService : INotaService
{
    private readonly INotaRepository _notaRepository;

    public NotaService(INotaRepository notaRepository)
    {
        _notaRepository = notaRepository;
    }

    public async Task<Nota> BuscarNotaPorId(int idNota)
    {
        return await _notaRepository.BuscarNotaPorId(idNota);
    }

    public async Task<List<Nota>> BuscarNotas()
    {
        return await _notaRepository.BuscarNotas();
    }
    public async Task Adicionar(Nota nota)
    {
        await _notaRepository.Adicionar(nota);
    }
    public async Task AtualizarNota(Nota nota)
    {
        await _notaRepository.AtualizarNota(nota);
    }

    public async Task ExcluirNota(int idNota)
    {
        await _notaRepository.ExcluirNota(idNota);
    }
}

