namespace Projetoprog.Interfaces
{
    public interface IDAO
    {
        bool Salvar();
        bool Atualizar();
        bool Excluir(int id);
    }
}