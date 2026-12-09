using BisnessLayerProject;
using ModelProject;
using ModelProject.DTOs;
using System;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Web.Http;

namespace ApiLayerProject.Controllers
{
    public class AuthController : ApiController
    {
        [AllowAnonymous]
        [Route("api/auth/login")]
        [HttpPost]
        [RateLimit(5, 60)]
        public IHttpActionResult Login([FromBody] LoginRequest login)
        {
            if (login == null) { return BadRequest(); }

            User user = UserService.FindByUserName(login.UserName);
            if (user.UserId == 0 || !user.isActive) { return Unauthorized(); }

            if (!BCrypt.Net.BCrypt.Verify(login.Password ,user.Password))
            {
                return Unauthorized();
            }

            string refreshToken = RefreshTokenService.CreateRefreshToken(user.UserId);
            if (refreshToken == null) return InternalServerError();

            string accesToken = TokenOpService.generateToken(user);
            if (accesToken == null) return InternalServerError();

            Debug.WriteLine("refresh token(login) : " + refreshToken);
            var response = Request.CreateResponse(HttpStatusCode.OK, new TokenResponse(accesToken, null));
            response.Headers.Add("Set-Cookie",
                     $"refreshToken={refreshToken}; Path=/api/auth; HttpOnly; Secure; SameSite=None; Expires={DateTimeOffset.UtcNow.AddDays(7).ToString("R")}");
            return ResponseMessage(response);
        }

        [AllowAnonymous]
        [Route("api/auth/refresh")]
        [HttpPost]
        [RateLimit(5,60)]
        public IHttpActionResult refreshToken()
        {
            var cookie = Request.Headers.GetCookies("refreshToken").FirstOrDefault();
            if (cookie == null) return Unauthorized();

            string refreshToken = cookie["refreshToken"].Value;
            if (string.IsNullOrEmpty(refreshToken)) return Unauthorized();

            string hash = TokenOpService.HashToken(refreshToken);
            var stored = RefreshTokenService.GetByTokenHash(hash);

            if (stored == null) return Unauthorized();
            if (stored.RevokeAt != null) return Unauthorized();
            if (stored.ExpireAt <= DateTime.UtcNow) return Unauthorized();

            string newRefreshToken = RefreshTokenService.RotateToken(hash, stored.UserID);
            if (newRefreshToken == null) return InternalServerError();

            User user = UserService.FindByID(stored.UserID);
            string newAccesToken = TokenOpService.generateToken(user);
            if (newAccesToken == null) return InternalServerError();

            var response = Request.CreateResponse(HttpStatusCode.OK, new TokenResponse(newAccesToken, null));
            response.Headers.Add("Set-Cookie",
                $"refreshToken={newRefreshToken}; Path=/api/auth; HttpOnly; Secure; SameSite=None; Expires={DateTimeOffset.UtcNow.AddDays(7).ToString("R")}");
            return ResponseMessage(response);
        }

        //[Route("api/auth/refresh")]
        //[HttpPost]
        //[AllowAnonymous]
        //[RateLimit(5,60)]
        //public IHttpActionResult refreshToken([FromBody] string token)
        //{
        //    if (string.IsNullOrWhiteSpace(token)) return BadRequest();

        //    string hash = TokenOpService.HashToken(token);
        //    var stored = RefreshTokenService.GetByTokenHash(hash);

        //    if (stored == null) return Unauthorized();
        //    if (stored.RevokeAt != null) return Unauthorized();
        //    if (stored.ExpireAt <= DateTime.UtcNow) return Unauthorized();

        //    string refreshToken = RefreshTokenService.RotateToken(hash, stored.UserID);
        //    if(refreshToken==null)  return InternalServerError();

        //    User user = UserService.FindByID(stored.UserID);
        //    string accesToken = TokenOpService.generateToken(user);
        //    if (accesToken == null) return InternalServerError();

        //    return Ok(new TokenResponse(accesToken,refreshToken));
        //}

        [Route("api/auth/logout")]
        [HttpPost]
        public IHttpActionResult Lgout()
        {
            var principal = User as ClaimsPrincipal;

            if (principal == null || !principal.Identity.IsAuthenticated)
            {
                return Ok();
            }

            var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out int userId))
                return InternalServerError();

            if(!RefreshTokenService.RevokeAllForUser(userId)) return InternalServerError();

            return Ok();
        }

    }
}