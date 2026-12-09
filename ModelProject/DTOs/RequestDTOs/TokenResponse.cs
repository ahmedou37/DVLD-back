using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelProject.DTOs
{
    public class TokenResponse
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }

        public TokenResponse() { }
        public TokenResponse(string accesToken, string refreshToken)
        {
            this.AccessToken= accesToken;
            this.RefreshToken = refreshToken;
        }
    }
}
