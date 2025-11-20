# Versão final gerada - APS (.NET Core)

Arquivos adicionados/atualizados:
- Domain: Categoria, Produto
- Infrastructure: AppDbContext, CategoriaRepository
- Application: DTOs, ViewModels, MapsterConfig
- Shared: Validações customizadas
- Presentation: CategoriaController, Views (Index + Partial), ServiceCollectionExtensions

Como rodar localmente:
1. Ajuste a connection string `DefaultConnection` no appsettings.json.
2. Abra a solução no Visual Studio/VS Code.
3. `dotnet restore`
4. `dotnet tool install --global dotnet-ef` (se necessário)
5. `dotnet ef migrations add InitialCreate` e `dotnet ef database update`
6. Rode o projeto e acesse `/Categoria`.


