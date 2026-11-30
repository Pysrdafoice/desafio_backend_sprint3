using Sprint3.DTOs;

namespace Sprint3.Services;

public class IPessoaService
{
    Task<IEnumerable<PessoaDto>> ListarPessoas();
    Task Criar(PessoaDto pessoadto);

    Task DeletarPessoaPeloId(int id);


}
