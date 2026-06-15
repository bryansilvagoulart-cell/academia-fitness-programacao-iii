using Projetoprog.DAO;
using Projetoprog.Models;

namespace Projetoprog.Services
{
    public class LogService
    {
        private LogDAO logDAO = new LogDAO();

        public void RegistrarLog(
            string usuario,
            string acao,
            string descricao,
            string tipoEvento)
        {
            LogSistema log = new LogSistema
            {
                Usuario = usuario,
                Acao = acao,
                Descricao = descricao,
                TipoEvento = tipoEvento,
                DataHora = DateTime.Now
            };

            logDAO.Registrar(log);
        }

        public List<LogSistema> ListarTodos()
        {
            return logDAO.ListarTodos();
        }
    }
}