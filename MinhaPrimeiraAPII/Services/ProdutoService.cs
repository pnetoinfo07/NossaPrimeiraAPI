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

        public static void Adicionar(Produto produto)
        {
            Produtos.Add(produto);
        }
        public static void Remover(int id)
        {
            Produto p = Produtos.Find(produto => produto.Id == id);
            Produtos.Remove(p);
        }
    }
}
