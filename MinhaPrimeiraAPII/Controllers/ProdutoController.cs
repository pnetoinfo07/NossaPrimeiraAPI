using Microsoft.AspNetCore.Mvc;
using MinhaPrimeiraAPII.Entidades;
using MinhaPrimeiraAPII.Services;

namespace MinhaPrimeiraAPII.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        [HttpGet("Listar")]
        public List<Produto> Listar()
        {
            return ProdutoService.Produtos;
        }
        [HttpPost("New")]
        public string Adicionar(Produto produto)
        {
            ProdutoService.Adicionar(produto);
            return "Produto adicionado com sucesso";
        }
        [HttpDelete("Delete")]
        public string Remover(int id)
        {
            ProdutoService.Remover(id);
            return "Produto removido com sucesso";
        }
    }
}