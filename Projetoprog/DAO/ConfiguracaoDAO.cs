using Projetoprog.Data;
using Projetoprog.Interfaces;
using Projetoprog.Models;

namespace Projetoprog.DAO
{
    public class ConfiguracaoDAO : IDAO

    {
        private ConexaoSQLite conexao = new ConexaoSQLite();

        public void SalvarConfiguracao(string chave, string valor)
        {
            var existente = conexao.Conexao
                .Table<ConfiguracaoLocal>()
                .FirstOrDefault(c => c.Chave == chave);

            if (existente == null)
            {
                conexao.Conexao.Insert(new ConfiguracaoLocal
                {
                    Chave = chave,
                    Valor = valor
                });
            }
            else
            {
                existente.Valor = valor;
                conexao.Conexao.Update(existente);
            }
        }

        public string BuscarConfiguracao(string chave)
        {
            var config = conexao.Conexao
                .Table<ConfiguracaoLocal>()
                .FirstOrDefault(c => c.Chave == chave);

            return config?.Valor ?? "";
        }

        public bool Salvar() { return false; }
        public bool Atualizar() { return false; }
        public bool Excluir(int id) { return false; }
    }
}