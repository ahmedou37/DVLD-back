using System;
using System.Collections.Generic;
using System.Linq;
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

        public User(int  userId, string userName, string password, bool isActive)
        {
            UserId = userId;
            UserName = userName;
            Password = password;
            this.isActive = isActive;
        }
        public User(int userId, string userName, string password, bool isActive ,int PersonID)
        {
            UserId = userId;
            UserName = userName;
            Password = password;
            this.isActive = isActive;
            this.PersonID= PersonID;
        }
        public User() { }
    }
}
