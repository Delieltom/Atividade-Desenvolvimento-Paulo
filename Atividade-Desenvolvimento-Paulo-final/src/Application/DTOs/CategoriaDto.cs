using System;
using System.Collections.Generic;

namespace Application.DTOs
{
    public class CategoriaDto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public List<ProdutoDto> Produtos { get; set; } = new List<ProdutoDto>();
    }
}
