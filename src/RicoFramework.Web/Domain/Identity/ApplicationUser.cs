using Microsoft.AspNet.Identity.EntityFramework;

namespace RicoFramework.Web.Domain.Identity
{
    public class ApplicationUser : IdentityUser
    {
        /// <summary>FK para o perfil de dominio (Usuario) dono das contas, cartoes, metas e orcamentos.</summary>
        public int UsuarioId { get; set; }
    }
}
