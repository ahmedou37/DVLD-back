using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Routing;
using System.Threading;
using BisnessLayerProject;


namespace ApiLayerProject
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        private static Timer _cleanupTimer;

        protected void Application_Start()
        {
            GlobalConfiguration.Configure(WebApiConfig.Register);

            _cleanupTimer = new Timer(_ =>
            {
                try { RefreshTokenService.DeleteExpiredTokens(30); }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            }, null, TimeSpan.Zero, TimeSpan.FromDays(15));
        }

        protected void Application_End()
        {
            _cleanupTimer?.Dispose();
        }
    }
}
