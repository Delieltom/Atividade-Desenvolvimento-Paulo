using Shared.Validations;
using System;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels
{
    public class CategoriaViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório")]
        [NotEmptyOrWhitespace]
        [StringLength(100, ErrorMessage = "Nome deve ter no máximo 100 caracteres")]
        public string Nome { get; set; }

        [MaxWords(20)]
        [StringLength(500)]
        public string Descricao { get; set; }
    }
}
