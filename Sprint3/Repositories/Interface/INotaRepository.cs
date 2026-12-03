using Sprint3.Models;

namespace Sprint3.Repositories.Interface;

public interface INotaRepository
{
    Task Adicionar(Nota nota);

    Task ExcluirNota(int idNota);

    Task AtualizarNota(Nota nota);

    Task<Nota> BuscarNotaPorId(int idNota);

    Task<List<Nota>> BuscarNotas();
    Task<List<Nota>> BuscarNotasPorUnidade(int unidade);
    Task<List<Nota>> BuscarNotasPorMateria(Materias materia);

    Task<List<Nota>> BuscarNotasPorAluno(Aluno matriculaAluno);


}
