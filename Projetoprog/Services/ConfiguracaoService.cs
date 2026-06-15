using Projetoprog.DAO;
using Projetoprog.Interfaces;

namespace Projetoprog.Services
{
    public class ConfiguracaoService : IService
    {
        private ConfiguracaoDAO configuracaoDAO = new ConfiguracaoDAO();

        public void Salvar(string chave, string valor)
        {
            configuracaoDAO.SalvarConfiguracao(chave, valor);
        }

        public string Buscar(string chave)
        {
            return configuracaoDAO.BuscarConfiguracao(chave);
        }

        public bool ValidarDados()
        {
            return false;
        }
    }
}