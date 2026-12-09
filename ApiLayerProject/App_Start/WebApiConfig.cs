using System.Web.Http;
using System.Web.Http.Cors;

namespace ApiLayerProject
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {

            config.EnableCors(new EnableCorsAttribute(
                    "http://127.0.0.1:5500,http://127.0.0.1:3000,http://localhost:4200,https://localhost:4200",
                    "*",
                    "*"
             ){ SupportsCredentials = true });

            config.Filters.Add(new AuthorizeAttribute());
            config.Filters.Add(new RateLimitAttribute(300, 180));

            config.MapHttpAttributeRoutes();
            config.Formatters.Remove(config.Formatters.XmlFormatter);

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

        }
    }
}
