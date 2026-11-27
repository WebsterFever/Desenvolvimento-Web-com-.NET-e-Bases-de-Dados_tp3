# TP3 – Desenvolvimento Web com .NET e Bases de Dados

Projeto do Instituto Infnet desenvolvido com **ASP.NET Core Razor Pages**, **Entity Framework Core** e **SQLite**.

## Exercício 1 – Criando o Projeto e Estruturando o DbContext

Foi criada a aplicação `CityBreaks.Web` e configurado o acesso ao banco SQLite.

### Requisitos do enunciado

- [x] Criar um projeto Razor Pages chamado `CityBreaks.Web`.
- [x] Adicionar o pacote NuGet `Microsoft.EntityFrameworkCore.Sqlite`.
- [x] Criar a pasta `Data` com a classe `CityBreaksContext : DbContext`.
- [x] Adicionar `DbSet<Country> Countries { get; set; }` ao contexto.
- [x] Configurar o SQLite local em `appsettings.json`.
- [x] Registrar `CityBreaksContext` com `AddDbContext` em `Program.cs`.

O modelo `Models/Country.cs` contém propriedades mínimas (`Id` e `Name`) para compilar. Novos campos poderão ser adicionados conforme os próximos exercícios.

### Estrutura

```text
Exercicio1/CityBreaks.Web/
├── Exercicio1.CityBreaks.Web.csproj
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
├── Data/
│   └── CityBreaksContext.cs
├── Models/
│   └── Country.cs
├── Pages/
│   ├── Index.cshtml
│   ├── Index.cshtml.cs
│   ├── Error.cshtml
│   ├── Error.cshtml.cs
│   ├── _ViewImports.cshtml
│   ├── _ViewStart.cshtml
│   └── Shared/
│       └── _Layout.cshtml
└── Properties/
    └── launchSettings.json
```

### Executar no Visual Studio 2022

1. Clone este repositório.
2. Abra `Exercicio1/CityBreaks.Web/Exercicio1.CityBreaks.Web.csproj` no Visual Studio 2022 com suporte a ASP.NET e desenvolvimento web e .NET 8 SDK.
3. Restaure os pacotes NuGet (geralmente automaticamente).
4. Execute com **F5** ou **Ctrl+F5**.

Alternativamente, com o SDK do .NET 8 instalado:

```bash
dotnet restore Exercicio1/CityBreaks.Web/Exercicio1.CityBreaks.Web.csproj
dotnet run --project Exercicio1/CityBreaks.Web/Exercicio1.CityBreaks.Web.csproj
```

> **SQLite:** a conexão está definida como `Data Source=citybreaks.db`. O arquivo será criado quando o banco for efetivamente inicializado (por exemplo, por uma migration aplicada). Este exercício pede apenas a configuração do contexto, não a criação de migrations.

### Atualizar o projeto local

```bash
git pull origin main
```
