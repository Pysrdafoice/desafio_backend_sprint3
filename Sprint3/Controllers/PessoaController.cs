using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sprint3.Data;

namespace Sprint3.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PessoaController : ControllerBase
{
    private readonly AppDbContext _appDbContext;

    public PessoaController(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }
    



     

    
}
