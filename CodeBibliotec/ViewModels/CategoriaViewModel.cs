using CodeBibliotec.Domains;
using System.ComponentModel.DataAnnotations;

namespace CodeBibliotec.ViewModels
{
    public class CategoriaViewModel
    {
        [Required(ErrorMessage = "O nome da categoria é obrigatório")]
        [StringLength(50, ErrorMessage = "O nome da categoria não pode exceder 50 caracteres")]

        public string Nome { get; set; }
    }
}
