using Sprint3.DTOs;
using Sprint3.Models;

namespace Sprint3.Services;

public interface ISalaService
{

    Task<List<Sala>> BuscarSalas();
    Task Adicionar(Sala sala);
    Task ExcluirSala(int idSala);
    Task<Sala> BuscarSalaPorId(int idSala);

}
