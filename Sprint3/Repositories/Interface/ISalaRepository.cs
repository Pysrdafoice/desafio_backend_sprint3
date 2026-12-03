using Sprint3.Models;

namespace Sprint3.Repositories.Interface;

public interface ISalaRepository
{
    Task Adicionar(Sala sala);

    Task ExcluirSala(int idSala);

    Task AtualizarSala(Sala sala);

    Task<Sala> BuscarSalaPorId(int idSala);

    Task<List<Sala>> BuscarSalas();
}


