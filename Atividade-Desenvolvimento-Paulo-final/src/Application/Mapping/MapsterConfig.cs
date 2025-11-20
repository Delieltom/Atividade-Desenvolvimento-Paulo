using Application.DTOs;
using Domain.Entities;
using Mapster;

namespace Application.Mapping
{
    public static class MapsterConfig
    {
        public static void RegisterMappings()
        {
            TypeAdapterConfig<Categoria, CategoriaDto>.NewConfig();
            TypeAdapterConfig<Produto, ProdutoDto>.NewConfig();
            TypeAdapterConfig<CategoriaDto, Categoria>.NewConfig().IgnoreNullValues(true);
            TypeAdapterConfig<ProdutoDto, Produto>.NewConfig().IgnoreNullValues(true);
        }
    }
}
