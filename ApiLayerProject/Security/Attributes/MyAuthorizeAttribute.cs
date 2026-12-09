using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Security.Principal;
using System.Web.Http;
using System.Web.Http.Controllers;

public class MyAuthorizeAttribute : AuthorizeAttribute
{
    protected override void HandleUnauthorizedRequest(HttpActionContext ctx)
    {
        //var principal = ctx.RequestContext.Principal;

        //if (principal == null || !principal.Identity.IsAuthenticated))//the global authorize already checks those
        //{
        //    base.HandleUnauthorizedRequest(ctx);
        //    return;
        //}

        ctx.Response = new HttpResponseMessage(HttpStatusCode.Forbidden );
    }
}