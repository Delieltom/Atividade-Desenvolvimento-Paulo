using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Universidade.Dominio.Entidades
{
    public class Curso
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        [Required]
        [StringLength(100)]
        public string Titulo { get; private set; }

        [Range(0, 50)]
        public int Creditos { get; private set; }

        public ICollection<Matricula> Matriculas { get; private set; } = new List<Matricula>();

        protected Curso() { }

        public Curso(string titulo, int creditos)
        {
            Titulo = titulo ?? throw new ArgumentNullException(nameof(titulo));
            Creditos = creditos;
        }

        public void Atualizar(string titulo, int creditos)
        {
            Titulo = titulo ?? throw new ArgumentNullException(nameof(titulo));
            Creditos = creditos;
        }
    }
}
