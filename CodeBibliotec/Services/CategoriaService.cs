using CodeBibliotec.Domains;
using CodeBibliotec.Interfaces;
using CodeBibliotec.Repositories;
using CodeBibliotec.ViewModels;

namespace CodeBibliotec.Services
{
    public class CategoriaService : ICategoriaService
    {

        public readonly ICategoriaRepository _categoriaRepository;

        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }






        public async Task<bool> AtualizarCategoriaAsync(int id, CategoriaViewModel categoriaViewModel)
        {
            var categoria = new Categorium
            {
                Id = id,
                Nome = categoriaViewModel.Nome,
            };

            return await _categoriaRepository.AtualizarCategoriaAsync(id, categoria);
        }






        public async Task<CategoriaResponseDto> CadastrarCategoriaAsync(CategoriaViewModel categoriaViewModel)
        {
            var categoria = new Categorium
            {
                Nome = categoriaViewModel.Nome,
            };

            //if (categoriaViewModel.Nome != null && categoriaViewModel.Nome.Any())
            //{
            //    categoria.IdLivros = categoriaViewModel.LivrosIds.Select(id => new Categorium { Id = id, Nome = string.Empty }).ToList();
            //}

            var response = await _categoriaRepository.CadastrarCategoriaAsync(categoria);

            return MapToCategoriaResponseDto(response);
        }

        public async Task<bool> DeletarCategoriaAsync(int id)
        {
            return await _categoriaRepository.DeletarCategoriaAsync(id);
        }

      





        public async Task<CategoriaResponseDto> ObterCategoriaPorIdAsync(int id)
        {
            var categoria = await _categoriaRepository.ObterCategoriaPorIdAsync(id);
            return MapToCategoriaResponseDto(categoria);
        }

     




        public async Task<List<CategoriaResponseDto>> ObterTodasCategoriasAsync()
        {
            var categorias = await _categoriaRepository.ObterTodasCategoriasAsync();

            return categorias.Select(MapToCategoriaResponseDto).ToList();
        }






        private CategoriaResponseDto MapToCategoriaResponseDto(Categorium categoria)
        {
            if (categoria == null)
            {
                return null;
            }

            return new CategoriaResponseDto
            {
                Id = categoria.Id,
                Nome = categoria.Nome,
            };
        }


    }
}
