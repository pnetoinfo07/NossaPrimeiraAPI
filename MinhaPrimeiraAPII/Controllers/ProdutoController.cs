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
        public string Adicionar(string descricao)
        {
            ProdutoService.Adicionar(descricao);
            return "Produto adicionado com sucesso";
        }
        [HttpDelete("Delete")]
        public string Remover(string nome)
        {
            ProdutoService.Remover(nome);
            return "Produto removido com sucesso";
        }
    }
}