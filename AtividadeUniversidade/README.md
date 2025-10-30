# SistemaUniversidade (exemplo)
Projeto exemplo com Clean Architecture + DDD em Português.

## Como rodar (resumo)
1. Instale o .NET 8 SDK (ou 6 se preferir).
2. Configure a connection string em `Universidade.WebUI/appsettings.json` ou via Environment Variables.
3. Na pasta do projeto `Universidade.WebUI`, execute:
   - `dotnet restore`
   - `dotnet ef migrations add Inicial -s Universidade.WebUI -p Universidade.Infraestrutura` (se tiver o pacote de tools instalado)
   - `dotnet ef database update -s Universidade.WebUI -p Universidade.Infraestrutura`
   - `dotnet run --project Universidade.WebUI`
4. Abra `https://localhost:5001` (ou a porta exibida).

## Observações
- Este repositório contém os arquivos essenciais para começar. Ajustes finos (csproj, dependências EF Core, pacotes) devem ser feitos localmente.
- Recomenda-se criar a solution e adicionar os projetos com `dotnet new classlib` / `dotnet new mvc` e apontar referências entre projetos conforme preferir.
