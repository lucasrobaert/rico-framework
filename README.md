# Rico Framework

Plataforma de gestao financeira pessoal/familiar. ASP.NET MVC 5 sobre .NET Framework 4.8,
Razor views, bootstrap 100% classico via `Global.asax.cs` (padrao ASP.NET Framework/MVC5),
sem OWIN/Katana. Entity Framework 6 (Code First + Migrations) para dados e Forms Authentication
(`System.Web.Security`) para login, usando o `UserManager` do ASP.NET Identity Core apenas para
hash/validacao de senha e controle de lockout (sem middleware, sem `SignInManager`).

Estrutura pensada para facilitar uma futura migracao ao .NET 10: dominio (`Domain`) sem
dependencias de `System.Web`, camada de dados isolada (`Infrastructure/Data`), controllers finos
que so orquestram consultas/DTOs (`Models/ViewModels`).

## Requisitos

- Windows + Visual Studio 2019/2022 (ou `msbuild`/`nuget.exe` via linha de comando)
- .NET Framework 4.8 Developer Pack
- SQL Server LocalDB (ou instancia SQL Server completa)
- NuGet (restauracao via `packages.config`, sem `PackageReference`)

> Este projeto foi desenvolvido/gerado fora do Windows, sem acesso a `msbuild`/Visual Studio.
> As referencias de pacote em `RicoFramework.Web.csproj` apontam para
> `..\..\packages\<Pacote>.<Versao>\lib\...`, exatamente onde o `nuget restore` os coloca.
> Ainda nao foi compilado localmente — siga os passos abaixo em uma maquina Windows antes do
> primeiro build.

## Estrutura do projeto

```
RicoFramework.sln
src/RicoFramework.Web/
  Global.asax.cs                 Application_Start: areas, rotas, filtros, EF init
  App_Start/                    RouteConfig, FilterConfig, IdentityConfig
                                 (ApplicationUserManager, sem OWIN)
  Domain/
    Entities/                   Usuario, ContaBancaria, CartaoCredito, Fatura, ItemFatura,
                                 Categoria, Lancamento, RegraRecorrencia, Orcamento,
                                 MetaFinanceira, AporteMeta
    Enums/                      TipoConta, TipoLancamento, StatusFatura, TipoCategoria,
                                 FrequenciaRecorrencia
    Identity/                   ApplicationUser (IdentityUser + UsuarioId)
  Infrastructure/Data/
    ApplicationDbContext.cs     DbSets + Fluent API (cascade rules)
    Migrations/Configuration.cs Seed (categorias padrao, usuario demo, dados de exemplo)
  Controllers/                  Dashboard, Contas, Cartoes, Lancamentos, Categorias,
                                 Orcamentos, Metas, Account
  Models/ViewModels/            ViewModels usados pelas Views
  Views/                        Razor views (.cshtml)
```

## Configuracao

1. Abra `RicoFramework.sln` no Visual Studio.
2. Restaure os pacotes NuGet (`packages.config`): botao direito na solucao > *Restore NuGet
   Packages*, ou `nuget restore RicoFramework.sln`.
3. Ajuste a connection string `DefaultConnection` em `src/RicoFramework.Web/Web.config` se
   necessario (por padrao usa LocalDB `(LocalDb)\MSSQLLocalDB`).

## Migrations (EF6 Code First)

O `Global.asax.cs` configura `MigrateDatabaseToLatestVersion<ApplicationDbContext, Configuration>`
como inicializador, e `Configuration.cs` tem `AutomaticMigrationsEnabled = true` +
`AutomaticMigrationDataLossAllowed = true` — o banco e criado/atualizado automaticamente no
primeiro acesso a cada mudanca de modelo, sem precisar rodar `Add-Migration` manualmente durante
o desenvolvimento. Essa e uma escolha deliberada para agilizar a fase de iteracao; **para
producao**, o recomendado e desabilitar as duas flags e passar a versionar migrations de verdade:

```powershell
# Package Manager Console, com o projeto RicoFramework.Web selecionado como Default project
Enable-Migrations
Add-Migration InitialCreate
Update-Database
```

Se aparecer o erro `AutomaticMigrationsDisabledException` (schema do banco nao bate com o
modelo atual e migrations automaticas estao desligadas), a saida mais simples em ambiente de
dev e apagar o banco (`DROP DATABASE RicoFramework` ou deletar o `.mdf`/`.ldf` em `App_Data`) e
deixar o inicializador recriar tudo do zero na proxima requisicao.

Apos isso, rodar a aplicacao (F5) ja aplica a migration e popula o banco com dados de exemplo
(usuario demo, categorias padrao, contas, cartao, lancamentos, meta).

## Login de demonstracao

Apos o seed:

- **Email:** `demo@rico.local`
- **Senha:** `Demo@123`

Ou crie uma conta nova em `/Account/Register` (cria o `Usuario` de dominio junto com o
`ApplicationUser` do Identity).

## Telas principais

- **Dashboard** (`/`): saldo consolidado, receitas/despesas do mes, gastos por categoria,
  progresso dos orcamentos do mes.
- **Lancamentos**: receitas, despesas e transferencias entre contas, com filtro por conta,
  categoria e mes/ano.
- **Cartoes / Faturas**: cartoes de credito, faturas mensais, itens com suporte a parcelamento,
  fechamento e pagamento de fatura.
- **Categorias**: arvore hierarquica (self-referencing), com bloqueio de exclusao quando ha
  subcategorias ou lancamentos vinculados.
- **Orcamentos** e **Metas**: CRUD basico, com calculo de percentual consumido/atingido e
  historico de aportes.

## Notas de arquitetura

- **Sem OWIN**: `MvcApplication.Application_Start` (Global.asax.cs) e o unico ponto de bootstrap
  — registra areas, rotas, filtros globais e o inicializador de migrations do EF, no padrao
  classico ASP.NET Framework/MVC5. Login usa Forms Authentication
  (`FormsAuthentication.SetAuthCookie`/`SignOut`, configurado em `Web.config` via
  `<authentication mode="Forms">`); `AccountController` guarda o email no `Name` do ticket (para
  exibicao) e o Id do `ApplicationUser` no `UserData` (usado por `RicoControllerBase` para
  resolver o `Usuario` de dominio). O `UserManager` (`Microsoft.AspNet.Identity.Core` +
  `.EntityFramework`) e usado só para hashing de senha e lockout — não há `Microsoft.Owin.*`,
  `Microsoft.AspNet.Identity.Owin` nem `SignInManager` em lugar nenhum do projeto.
- **Sem bundling/minificacao**: `System.Web.Optimization`/`WebGrease` foram removidos (a dupla
  e uma fonte classica de erros de versao/assinatura forte em maquinas Windows atuais).
  jQuery, jQuery Validate e Bootstrap sao carregados via CDN direto em
  `Views/Shared/_Layout.cshtml`; `Content/site.css` continua sendo um arquivo local simples.
- **Cascade delete**: configurado via Fluent API em `ApplicationDbContext.OnModelCreating` para
  evitar o erro "multiple cascade paths" do SQL Server — por exemplo, `Categoria` (self-ref) e
  `RegraRecorrencia -> Lancamento` nao cascateiam, pois `Lancamento` ja cascateia a partir de
  `ContaBancaria` (conta de origem).
- **Loading**: `DashboardController` demonstra eager loading (`Include`) para saldo de contas e
  explicit loading (`Entry(...).Reference(...).Load()`) para a categoria de cada orcamento.
