using System.Data.Entity;
using System.Web.Mvc;
using System.Web.Routing;
using RicoFramework.Web.App_Start;
using RicoFramework.Web.Infrastructure.Data;
using RicoFramework.Web.Infrastructure.Data.Migrations;

namespace RicoFramework.Web
{
    /// <summary>
    /// Ponto de entrada padrao do ASP.NET Framework/MVC5 (sem OWIN). Registra areas, rotas e
    /// filtros globais e o inicializador de migrations do EF. Autenticacao via Forms
    /// Authentication classica (ver AccountController e Web.config). Sem bundling/minificacao
    /// (System.Web.Optimization/WebGrease) — jQuery/Bootstrap sao carregados via CDN em
    /// Views/Shared/_Layout.cshtml.
    /// </summary>
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            Database.SetInitializer(
                new MigrateDatabaseToLatestVersion<ApplicationDbContext, Configuration>());
        }
    }
}
