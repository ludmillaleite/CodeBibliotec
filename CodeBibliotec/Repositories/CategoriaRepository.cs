using CodeBibliotec.Context;
using CodeBibliotec.Domains;
using CodeBibliotec.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CodeBibliotec.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly BibliotecContext _context;

        public CategoriaRepository(BibliotecContext context)
        {
            _context = context;
        }




        public async Task<bool> AtualizarCategoriaAsync(int id, Categorium categoria)
        {
            var categoriaExistente = await _context.Categoria
                .Include(c => c.IdLivros)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoriaExistente == null)
                return false;

            categoriaExistente.Nome = categoria.Nome;

            _context.Categoria.Update(categoriaExistente); //Atualiza as informações

            await _context.SaveChangesAsync(); //Salva as informações

            return true; //Confirmar que a atualização foi feita com sucesso
        }





        public async Task<Categorium> CadastrarCategoriaAsync(Categorium categoria)
        {
            if (categoria.IdLivros != null && categoria.IdLivros.Any()) //Any = Se existir
            {
                var livrosIds = categoria.IdLivros.Select(l => l.Id).ToList();

                categoria.IdLivros = await _context.Livros.Where(l => livrosIds.Contains(l.Id)).ToListAsync();
            }
            _context.Categoria.Add(categoria);

            await _context.SaveChangesAsync();

            return categoria;
        }

        public async Task<bool> DeletarCategoriaAsync(int id)
        {
            var categoria = await _context.Categoria.FirstOrDefaultAsync(c => c.Id == id);

            if (categoria == null)
                return false;

            _context.Categoria.Remove(categoria); //Remova
            await _context.SaveChangesAsync(); //Aguarda e salva

            return true;
        }

        public async Task<Categorium> ObterCategoriaPorIdAsync(int id)
        {
            return await _context.Categoria.Include(c => c.IdLivros).FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Categorium>> ObterTodasCategoriasAsync()
        {
            return await _context.Categoria.Include(c => c.IdLivros).ToListAsync();
        }
    }
}
