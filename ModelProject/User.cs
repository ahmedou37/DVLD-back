using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ModelProject
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool isActive { get; set; }
        public int PersonID { get; set; }
        public short Role { get; set;  }

        public User(int userId, string userName, string password, bool isActive,short role =0)
        {
            UserId = userId;
            UserName = userName;
            Password = password;
            this.isActive = isActive;
            Role=role;
        }
        public User(int userId, string userName, string password, bool isActive ,int PersonID , short role=0)
        {
            UserId = userId;
            UserName = userName;
            Password = password;
            this.isActive = isActive;
            this.PersonID= PersonID;
            Role = role;
        }
        public User() { }
    }
}
