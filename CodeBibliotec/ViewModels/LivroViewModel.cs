using System.ComponentModel.DataAnnotations;

namespace CodeBibliotec.ViewModels
{
    public class LivroViewModel
    {
        [Required(ErrorMessage = "O título é obrigatório")]
        //Required = obrigatório
        [StringLength(150, ErrorMessage = "O título não pode exceder 150 caracteres")]
        //StringLength = Tamanho do texto
        //Obs: Os atributos são adicionados sempre acima das ViewModels
        public string Titulo { get; set; }

        [Required(ErrorMessage = "O título é obrigatório")]
        [StringLength(150, ErrorMessage = "O autor não pode exceder 100 caracteres")]
        public string Autor { get; set; }

        [Required(ErrorMessage = "O ano de publicação é obrigatório")]
        [Range(0, 2026, ErrorMessage = "O ano deve ser válido")]
        public int AnoPublicacao { get; set; }

        [StringLength(20, ErrorMessage = "O status não pode exceder 20 caracteres")]
        public string Status { get; set; }

        public List<int>? CategoriaIds { get; set; } = new List<int>();
    }
}
