using CodeBibliotec.ViewModels;

namespace CodeBibliotec.Interfaces
{
    public interface ICategoriaService
    {
        Task<CategoriaResponseDto> CadastrarCategoriaAsync(CategoriaViewModel categoriaViewModel);
        Task<List<CategoriaResponseDto>> ObterTodasCategoriasAsync();
        Task<CategoriaResponseDto> ObterCategoriaPorIdAsync(int id);
        Task<bool> AtualizarCategoriaAsync(int id, CategoriaViewModel categoriaViewModel);
        Task<bool> DeletarCategoriaAsync(int id);
    }
}
