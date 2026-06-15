using Projetoprog.Interfaces;
using Projetoprog.Models;
using Projetoprog.Services;

namespace Projetoprog.Controllers
{
    public class LogController : IController
    {
        private LogService logService = new LogService();

        public List<LogSistema> ListarTodos()
        {
            return logService.ListarTodos();
        }
        public bool ExecutarAcao()
        {
            return false;
        }
    }
}