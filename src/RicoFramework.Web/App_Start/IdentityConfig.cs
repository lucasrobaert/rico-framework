using System;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using RicoFramework.Web.Domain.Identity;
using RicoFramework.Web.Infrastructure.Data;

namespace RicoFramework.Web.App_Start
{
    /// <summary>
    /// UserManager do ASP.NET Identity Core, sem nenhuma dependencia de OWIN. Instanciado sob
    /// demanda (por requisicao) diretamente no AccountController, sem middleware, sem Startup.
    /// </summary>
    public class ApplicationUserManager : UserManager<ApplicationUser>
    {
        public ApplicationUserManager(IUserStore<ApplicationUser> store)
            : base(store)
        {
        }

        public static ApplicationUserManager Create(ApplicationDbContext db)
        {
            var manager = new ApplicationUserManager(new UserStore<ApplicationUser>(db));

            manager.PasswordValidator = new PasswordValidator
            {
                RequiredLength = 6,
                RequireNonLetterOrDigit = false,
                RequireDigit = false,
                RequireLowercase = false,
                RequireUppercase = false
            };

            manager.UserLockoutEnabledByDefault = true;
            manager.DefaultAccountLockoutTimeSpan = TimeSpan.FromMinutes(5);
            manager.MaxFailedAccessAttemptsBeforeLockout = 5;

            return manager;
        }
    }
}
