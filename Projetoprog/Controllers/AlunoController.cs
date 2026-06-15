using Projetoprog.Interfaces;
using Projetoprog.Models;
using Projetoprog.Services;

namespace Projetoprog.Controllers
{
    public class AlunoController : IController
    {
        private AlunoService alunoService = new AlunoService();

        public bool SalvarAluno(Aluno aluno)
        {
            return alunoService.SalvarAluno(aluno);
        }

        public bool ExecutarAcao()
        {
            return true;
        }

        public List<Aluno> ListarTodos()
        {
            return alunoService.ListarTodos();
        }

        public List<Aluno> PesquisarPorNome(string nome)
        {
            return alunoService.PesquisarPorNome(nome);
        }

        public bool ExcluirAluno(int id)
        {
            return alunoService.ExcluirAluno(id);
        }

        public Aluno? BuscarPorId(int id)
        {
            return alunoService.BuscarPorId(id);
        }


        public bool AtualizarAluno(Aluno aluno)
        {
            return alunoService.AtualizarAluno(aluno);
        }

        public int ImportarAlunos(List<Aluno> alunos)
        {
            return alunoService.ImportarAlunos(alunos);
        }
    }
}