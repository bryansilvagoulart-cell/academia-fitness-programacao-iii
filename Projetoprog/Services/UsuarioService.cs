using Projetoprog.DAO;
using Projetoprog.Models;
using Projetoprog.Interfaces;

namespace Projetoprog.Services
{
    public class UsuarioService : IService
    {
        private UsuarioDAO usuarioDAO = new UsuarioDAO();

        public Usuario? FazerLogin(string email, string senha)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            {
                return null;
            }

            return usuarioDAO.BuscarPorEmailESenha(email, senha);
        }

        public bool ValidarDados()
        {
            return true;
        }
    }
}