using Projetoprog.Interfaces;
using Projetoprog.Models;
using Projetoprog.Services;

namespace Projetoprog.Controllers
{
    public class UsuarioController : IController
    {
        private UsuarioService usuarioService = new UsuarioService();

        public Usuario? Login(string email, string senha)
        {
            return usuarioService.FazerLogin(email, senha);
        }

        public bool ExecutarAcao()
        {
            return true;
        }
    }
}