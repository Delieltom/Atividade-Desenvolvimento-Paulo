using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Universidade.Dominio.Entidades
{
    public class Aluno
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        [Required]
        [StringLength(100)]
        public string NomeCompleto { get; private set; }

        [Required]
        [EmailAddress]
        public string Email { get; private set; }

        [Required]
        public DateTime DataMatricula { get; private set; }

        public ICollection<Matricula> Matriculas { get; private set; } = new List<Matricula>();

        protected Aluno() { }

        public Aluno(string nomeCompleto, string email, DateTime dataMatricula)
        {
            NomeCompleto = nomeCompleto ?? throw new ArgumentNullException(nameof(nomeCompleto));
            Email = email ?? throw new ArgumentNullException(nameof(email));
            DataMatricula = dataMatricula;
        }

        public void Atualizar(string nomeCompleto, string email)
        {
            NomeCompleto = nomeCompleto ?? throw new ArgumentNullException(nameof(nomeCompleto));
            Email = email ?? throw new ArgumentNullException(nameof(email));
        }
    }
}
