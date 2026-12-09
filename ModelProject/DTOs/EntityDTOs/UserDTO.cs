using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ModelProject
{
    public class UserDTO
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public bool isActive { get; set; }
        public int PersonID { get; set; }
        public short Role { get; set; }
        public string FullName { get; set; }

        public UserDTO(int userId, string userName, bool isActive, short role = 0)
        {
            UserId = userId;
            UserName = userName;
            this.isActive = isActive;
            Role = role;
            
        }
        public UserDTO(int userId, string userName, bool isActive, int PersonID, short role = 0, string fullName = null)
        {
            UserId = userId;
            UserName = userName;
            this.isActive = isActive;
            this.PersonID = PersonID;
            Role = role;
            FullName = fullName;
        }
        public UserDTO() { }
    }
}
