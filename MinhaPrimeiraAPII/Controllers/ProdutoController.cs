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
        [HttpGet("BuscarPorId")]
        public Produto BuscarPorId(int id)
        {
            return ProdutoService.BuscarPorId(id);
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
        [HttpPut("Editar")]
        public string Editar(int id, Produto novoProduto)
        {
            bool resultado = ProdutoService.Editar(id, novoProduto);
            if(resultado == false)
            {
                return "Ocorreu um erro na edição do Produto";
            }
            return "Produto editado com sucesso";
        }
    }
}