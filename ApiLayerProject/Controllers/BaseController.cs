using System.Security.Claims;
using System.Web.Http;

namespace ApiLayerProject.Controllers
{
    public abstract class BaseController : ApiController
    {
        protected int CurrentUserId
        {
            get
            {
                var principal = User as ClaimsPrincipal;
                var idClaim = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(idClaim, out int id) ? id : 0;
            }
        }

        protected bool IsAuthenticated =>
            User?.Identity?.IsAuthenticated == true;
    }
}