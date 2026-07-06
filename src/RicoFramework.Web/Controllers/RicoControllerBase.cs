using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using RicoFramework.Web.Infrastructure.Data;

namespace RicoFramework.Web.Controllers
{
    [Authorize]
    public abstract class RicoControllerBase : Controller
    {
        protected readonly ApplicationDbContext Db = new ApplicationDbContext();

        /// <summary>
        /// Id do Usuario (dominio) dono da sessao autenticada atual. Com Forms Authentication,
        /// User.Identity.Name guarda o email (para exibicao) e o Id do ApplicationUser vai no
        /// UserData do ticket (ver AccountController.Login/Register).
        /// </summary>
        protected int UsuarioAtualId
        {
            get
            {
                var applicationUserId = ((FormsIdentity)User.Identity).Ticket.UserData;
                return Db.Usuarios
                    .Where(u => u.ApplicationUserId == applicationUserId)
                    .Select(u => u.Id)
                    .Single();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Db.Dispose();

            base.Dispose(disposing);
        }
    }
}
