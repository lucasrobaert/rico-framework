using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using RicoFramework.Web.App_Start;
using RicoFramework.Web.Domain.Entities;
using RicoFramework.Web.Domain.Identity;
using RicoFramework.Web.Infrastructure.Data;
using RicoFramework.Web.Models.ViewModels;

namespace RicoFramework.Web.Controllers
{
    /// <summary>
    /// Autenticacao classica via Forms Authentication (System.Web.Security), sem OWIN. O
    /// UserManager do ASP.NET Identity Core e usado apenas para hash/validacao de senha e
    /// controle de lockout — nao ha middleware nem Startup envolvidos.
    /// </summary>
    [Authorize]
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db = new ApplicationDbContext();
        private readonly ApplicationUserManager _userManager;

        public AccountController()
        {
            _userManager = ApplicationUserManager.Create(_db);
        }

        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Email ou senha invalidos.");
                return View(model);
            }

            if (await _userManager.IsLockedOutAsync(user.Id))
            {
                ModelState.AddModelError("", "Conta bloqueada temporariamente por excesso de tentativas.");
                return View(model);
            }

            if (!await _userManager.CheckPasswordAsync(user, model.Password))
            {
                await _userManager.AccessFailedAsync(user.Id);
                ModelState.AddModelError("", "Email ou senha invalidos.");
                return View(model);
            }

            await _userManager.ResetAccessFailedCountAsync(user.Id);
            EmitirCookieAutenticacao(user, model.RememberMe);

            return RedirectToLocal(returnUrl);
        }

        [AllowAnonymous]
        public ActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var usuario = new Usuario { Nome = model.Nome, Email = model.Email };
            _db.Usuarios.Add(usuario);
            _db.SaveChanges();

            var appUser = new ApplicationUser { UserName = model.Email, Email = model.Email, UsuarioId = usuario.Id };
            var result = await _userManager.CreateAsync(appUser, model.Password);

            if (result.Succeeded)
            {
                usuario.ApplicationUserId = appUser.Id;
                _db.SaveChanges();

                EmitirCookieAutenticacao(appUser, isPersistent: false);
                return RedirectToAction("Index", "Dashboard");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Login", "Account");
        }

        private void EmitirCookieAutenticacao(ApplicationUser user, bool isPersistent)
        {
            var expiracao = isPersistent ? DateTime.Now.AddDays(14) : DateTime.Now.AddMinutes(30);

            var ticket = new FormsAuthenticationTicket(
                1, user.Email, DateTime.Now, expiracao, isPersistent, user.Id);

            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket))
            {
                HttpOnly = true,
                Secure = FormsAuthentication.RequireSSL
            };

            if (ticket.IsPersistent)
                cookie.Expires = ticket.Expiration;

            Response.Cookies.Add(cookie);
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Dashboard");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _userManager.Dispose();
                _db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
