using System;

namespace Universidade.Dominio.Entidades
{
    public class Matricula
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        public Guid AlunoId { get; private set; }
        public Aluno Aluno { get; private set; }

        public Guid CursoId { get; private set; }
        public Curso Curso { get; private set; }

        public DateTime DataInscricao { get; private set; } = DateTime.UtcNow;

        protected Matricula() { }

        public Matricula(Guid alunoId, Guid cursoId)
        {
            AlunoId = alunoId;
            CursoId = cursoId;
        }
    }
}
