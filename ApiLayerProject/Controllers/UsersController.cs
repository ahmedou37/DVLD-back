using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ModelProject;
using BisnessLayerProject;
using System.Web.Http.Controllers;

namespace ApiLayerProject.Controllers
{
    public class UsersController : ApiController
    {
        // GET api/<controller>
        public List<User> Get()
        {
            return UserService.FindAllUsers();
        }

        // GET api/<controller>/5
        public IHttpActionResult Get(int id)
        {
            if (id < 1) { return BadRequest(); }
            
            return Ok(UserService.FindByID(id));
        }

        // POST api/<controller>
        [HttpPost]
        public IHttpActionResult AddUser([FromBody] User user)
        {
            if (!ModelState.IsValid) { return BadRequest(); }
            int userID = UserService.AddUser(user);
            if (userID == 0) { return InternalServerError(); }

            return Ok(userID);
        }

        // PUT api/<controller>/5
        public IHttpActionResult Put(int id, [FromBody] User user)
        {
            if (id < 1) { return BadRequest(); }
            if (!UserService.IsUserExiste(id)) { return NotFound(); }

            return Ok(UserService.UpdateUser(id,user.UserName,user.isActive));
        }


        // DELETE api/<controller>/5
        public IHttpActionResult Delete(int id)
        {
            if (id<1){ return BadRequest(); }
            if (!UserService.IsUserExiste(id)) { return NotFound(); }

            return Ok(UserService.DeleteUser(id));
        }

        [Route("api/users/currentUser")]
        [HttpGet]
        public IHttpActionResult getCurrentUser()
        {
            return Ok(UserService.CurrentUser);
        }

        [Route("api/users/isUserNameExiste")]
        [HttpGet]
        public IHttpActionResult IsUserNameExiste([FromUri] string username)
        {
            return Ok(UserService.IsUserNameExiste(username));
        }

        [Route("api/users/login")]
        [HttpPost]
        public IHttpActionResult Login([FromBody] LoginDto login)
        {
            return Ok(UserService.login(login));
        }

        [Route("api/users/checkPassword/{userID}")]
        [HttpPost]
        public IHttpActionResult checkPassword([FromUri] int userID ,  [FromBody] string password)
        {
            return Ok(UserService.checkPassword(userID , password));
        }

        [Route("api/users/changePassword/{userID}")]
        [HttpPost]
        public IHttpActionResult changePassword([FromUri] int userID, [FromBody] string password)
        {
            return Ok(UserService.ChangePassword(userID, password));
        }

        [Route("api/users/logout")]
        [HttpPost]
        public void Lgout()
        {
          UserService.Logout();
        }
    }
}