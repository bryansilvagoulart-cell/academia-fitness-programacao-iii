using Projetoprog.DAO;
using Projetoprog.Models;
using Projetoprog.Interfaces;

namespace Projetoprog.Services
{
    public class AlunoService : IService
    {
        private AlunoDAO alunoDAO = new AlunoDAO();

        public bool SalvarAluno(Aluno aluno)
        {
            if (string.IsNullOrWhiteSpace(aluno.Nome))
            {
                return false;
            }

            return alunoDAO.Salvar(aluno);
        }

        public bool ValidarDados()
        {
            return true;
        }

        public List<Aluno> ListarTodos()
        {
            return alunoDAO.ListarTodos();
        }

        public List<Aluno> PesquisarPorNome(string nome)
        {
            return alunoDAO.PesquisarPorNome(nome);
        }

        public bool ExcluirAluno(int id)
        {
            return alunoDAO.Excluir(id);
        }

        public Aluno? BuscarPorId(int id)
        {
            return alunoDAO.BuscarPorId(id);
        }


        public bool AtualizarAluno(Aluno aluno)
        {
            return alunoDAO.Atualizar(aluno);
        }

        public int ImportarAlunos(List<Aluno> alunos)
        {
            int total = 0;

            foreach (var aluno in alunos)
            {
                bool jaExiste = ExisteAluno(aluno.Nome, aluno.Telefone);

                if (!jaExiste)
                {
                    bool salvou = SalvarAluno(aluno);

                    if (salvou)
                    {
                        total++;
                    }
                }
            }

            return total;
        }

        public bool ExisteAluno(string nome, string telefone)
        {
            return alunoDAO.ExisteAluno(nome, telefone);
        }
    }
}
