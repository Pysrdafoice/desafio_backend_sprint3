using Sprint3.DTOs;
using Sprint3.Models;

namespace Sprint3.Services;

public interface INotaService
{

    Task<List<Nota>> BuscarNotas();
    Task Adicionar(Nota nota);
    Task AtualizarNota(Nota nota);
    Task ExcluirNota(int idNota);
    Task<Nota> BuscarNotaPorId(int idNota);

}
