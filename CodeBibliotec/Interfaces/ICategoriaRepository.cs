using CodeBibliotec.Domains;

namespace CodeBibliotec.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<Categorium> CadastrarCategoriaAsync(Categorium categoria);
        Task<Categorium> ObterCategoriaPorIdAsync(int id);
        Task<List<Categorium>> ObterTodasCategoriasAsync();
        Task<bool> AtualizarCategoriaAsync(int id, Categorium categoria);
        Task<bool> DeletarCategoriaAsync(int id);

    }
}
