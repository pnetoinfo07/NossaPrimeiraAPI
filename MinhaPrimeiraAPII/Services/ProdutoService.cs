using MinhaPrimeiraAPII.Entidades;

namespace MinhaPrimeiraAPII.Services
{
    public static class ProdutoService
    {
        public static List<Produto> Produtos = new List<Produto>()
        { 
          new Produto() { Id=1, Nome = "Caneta", Preco = 5 },
          new Produto() { Id=2, Nome = "Borracha", Preco = 6 }
        };

        public static void Adicionar(string descricao)
        {
            //Produtos.Add(descricao);
        }
        public static void Remover(string nome)
        {
            //Produtos.Remove(nome);        
        }
    }
}
