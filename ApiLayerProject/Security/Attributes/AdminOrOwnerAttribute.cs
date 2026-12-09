using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;
using System.Web.Http.Controllers;


    public class AdminOrOwnerAttribute : AuthorizeAttribute
    {

    protected override bool IsAuthorized(HttpActionContext actionContext)
    {
        var principal = actionContext.ControllerContext.RequestContext.Principal as ClaimsPrincipal;
        //if (principal == null || principal.Identity == null || !principal.Identity.IsAuthenticated)//the global authorize already checks those
        //{
        //    return false;
        //}
        if (principal == null) return false;

        if (principal.IsInRole("admin"))
            return true;

        var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out int userId))
            return false;

        var values = actionContext.RequestContext.RouteData?.Values;
        if (values == null) return false;

        string routeIdValue = null;
        foreach (var key in new[] { "id", "userID" })
        {
            if (values.TryGetValue(key, out var v) && v != null)
            {
                routeIdValue = v.ToString();
                break;
            }
        }

        if (!int.TryParse(routeIdValue, out int routeId)) return false; 

        return userId == routeId;
    }

    protected override void HandleUnauthorizedRequest(HttpActionContext ctx)
        {
        //var principal = ctx.RequestContext.Principal;

        //if (principal == null || !principal.Identity.IsAuthenticated)//the global authorize already checks those
        //{
        //    base.HandleUnauthorizedRequest(ctx);
        //    return;
        //}

        ctx.Response = new HttpResponseMessage(HttpStatusCode.Forbidden);
        }
    }
