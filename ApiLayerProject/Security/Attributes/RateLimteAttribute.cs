using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

public class RateLimitAttribute : ActionFilterAttribute
{
    private readonly int _limit;
    private readonly int _windowSeconds;

    private class RequestInfo
    {
        public int Count { get; set; } 
        public DateTime WindowStart { get; set; }
    }

    private static readonly Dictionary<string, RequestInfo> Requests =
        new Dictionary<string, RequestInfo>();

    private static readonly object LockObject = new object();

    public RateLimitAttribute(int limit = 5, int windowSeconds = 60)
    {
        _limit = limit;
        _windowSeconds = windowSeconds;
    }

    public override void OnActionExecuting(HttpActionContext actionContext)
    {
        var customLimit = actionContext.ActionDescriptor
            .GetCustomAttributes<RateLimitAttribute>()
            .FirstOrDefault();

        if (customLimit != null && !ReferenceEquals(this, customLimit))//skip if it's has a custom attribute and not this excuted
            return;

        var ip = HttpContext.Current.Request.UserHostAddress ?? "unknown";

        var key = actionContext.ActionDescriptor.ActionName + "_" + ip;

        bool blocked = false;

        lock (LockObject)
        {
            if (DateTime.UtcNow.Second == 0) ClearExpiredRequests();

            if (!Requests.ContainsKey(key))
            {
                Requests[key] = new RequestInfo
                {
                    Count = 1,
                    WindowStart = DateTime.UtcNow
                };
            }
            else
            {
                var info = Requests[key];

                if ((DateTime.UtcNow - info.WindowStart).TotalSeconds
                    >= _windowSeconds)
                {
                    info.Count = 1;
                    info.WindowStart = DateTime.UtcNow;
                }
                else
                {
                    info.Count++;

                    if (info.Count > _limit)
                        blocked = true;
                }
            }
        }


        if (blocked)
        {
            actionContext.Response =actionContext.Request.CreateResponse((HttpStatusCode)429,"Too many requests. Please try again later.");
        }

    } 

    public static void ClearExpiredRequests()
    {
        Requests.Where(kv => (DateTime.UtcNow - kv.Value.WindowStart).TotalSeconds >= 180)
            .Select(kv => kv.Key).ToList()
            .ForEach(k => Requests.Remove(k));
    }
}