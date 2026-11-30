using Microsoft.AspNetCore.Mvc;
using MinhaPrimeiraAPII.Entidades;
using MinhaPrimeiraAPII.Services;

namespace MinhaPrimeiraAPII.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlunoController : ControllerBase
    {
        [HttpGet("Listar")]
        public List<Aluno> Listar()
        {
            return AlunoService.Alunos;
        }
    }
}
