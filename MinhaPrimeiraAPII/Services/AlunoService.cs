
using MinhaPrimeiraAPII.Entidades;

namespace MinhaPrimeiraAPII.Services
{
    public static class AlunoService
    {
        public static List<Aluno> Alunos = new List<Aluno>()
        {
            new Aluno(){ Id=1, Nome ="Paulo", Idade=25 },
            new Aluno(){ Id=2, Nome ="Ana", Idade=16 }
        };
    }
}
