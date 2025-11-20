using System;
using System.ComponentModel.DataAnnotations;

namespace Universidade.Aplicacao.DTOs
{
    public class AlunoViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(100)]
        public string NomeCompleto { get; set; }

        [Required(ErrorMessage = "Email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; }

        [Required]
        public DateTime DataMatricula { get; set; }
    }
}
