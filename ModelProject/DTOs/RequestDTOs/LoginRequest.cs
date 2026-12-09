using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelProject
{
    public class LoginRequest
    {
        public string UserName { get; set; }
        public string Password { get; set; }

        public LoginRequest() { }
        public LoginRequest(string username, string password) {
            this.UserName = username;
            Password= password;
        }
    }
}
