using Microsoft.IdentityModel.Tokens;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Jwt;
using Owin;
using System.Configuration;
using System.Text;

[assembly: OwinStartup(typeof(ApiLayerProject.Security.Startup))]

namespace ApiLayerProject.Security
{

    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            string secretKey = ConfigurationManager.AppSettings["JwtSecret"];

            app.UseJwtBearerAuthentication(
                new JwtBearerAuthenticationOptions
                {
                    AuthenticationMode = AuthenticationMode.Active,

                    TokenValidationParameters =
                        new TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidateAudience = true,
                            ValidateLifetime = true,
                            ValidateIssuerSigningKey = true,

                            ValidIssuer = ConfigurationManager.AppSettings["JwtIssuer"],
                            ValidAudience = ConfigurationManager.AppSettings["JwtAudience"],

                            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
                        }
                });
        }
    }
}