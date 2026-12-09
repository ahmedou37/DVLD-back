using BCrypt.Net;
using BisnessLayerProject;
using ModelProject;
using ModelProject.DTOs;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.UI.WebControls;

namespace ApiLayerProject.Controllers
{
    public class UsersController : ApiController
    {
        // GET api/<controller>
        [MyAuthorize(Roles ="admin")]
        public IHttpActionResult Get()
        {
            return Ok(UserService.FindAllUsers());
        }

        // GET api/<controller>/5
        [AdminOrOwner]
        public IHttpActionResult Get(int id)
        {
            if (id < 1) { return BadRequest(); }
            
            return Ok(UserService.FindUserDTOByID(id));
        }

        // POST api/<controller>
        [HttpPost]
        [MyAuthorize(Roles = "admin")]
        public IHttpActionResult AddUser([FromBody] User user)
        {
            if (!ModelState.IsValid) { return BadRequest(); }
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

            int userID = UserService.AddUser(user);
            if (userID == 0) { return InternalServerError(); }

            return Ok(userID);
        }

        // PUT api/<controller>/5
        [MyAuthorize(Roles = "admin")]
        public IHttpActionResult Put(int id, [FromBody] User user)
        {
            if (id < 1) { return BadRequest(); }
            if (!UserService.IsUserExiste(id)) { return NotFound(); }

            return Ok(UserService.UpdateUser(id,user.UserName,user.isActive));
        }


        // DELETE api/<controller>/5
        [MyAuthorize(Roles = "admin")]
        public IHttpActionResult Delete(int id)
        {
            if (id<1){ return BadRequest(); }
            if (!UserService.IsUserExiste(id)) { return NotFound(); }

            return Ok(UserService.DeleteUser(id));
        }


        [MyAuthorize(Roles ="admin")]
        [Route("api/users/isUserNameExiste")]
        [HttpGet]
        public IHttpActionResult IsUserNameExiste([FromUri] string username)
        {
            return Ok(UserService.IsUserNameExiste(username));
        }


        [Route("api/users/checkPassword/{userID}")]
        [HttpPost]
        [AdminOrOwner]
        public IHttpActionResult checkPassword([FromUri] int userID , [FromBody] string password)
        {
            User user = UserService.FindByID(userID);
            Debug.WriteLine(password);
            return Ok(BCrypt.Net.BCrypt.Verify(password.ToString(), user.Password));
        }

        [Route("api/users/changePassword/{userID}")]
        [HttpPost]
        [AdminOrOwner]
        public IHttpActionResult changePassword([FromUri] int userID, [FromBody] ChangePasswordRequest passwordRequest)
        {
            User user = UserService.FindByID(userID);

            if (!BCrypt.Net.BCrypt.Verify(passwordRequest.OldPassword, user.Password))
            {
                return BadRequest();
            }
            string newHashedPassword= BCrypt.Net.BCrypt.HashPassword(passwordRequest.NewPassword);
            return Ok(UserService.ChangePassword(userID,newHashedPassword));
        }

        //[Route("api/users/hash")]//hash all password
        //[HttpGet]
        //[AllowAnonymous]
        //public IHttpActionResult has()
        //{
        //    foreach (User u in UserService.FindAllUsers())
        //    {
        //        if (u.UserId == 1)
        //        {
        //            u.Password = BCrypt.Net.BCrypt.HashPassword(u.Password);
        //            UserService.ChangePassword(u.UserId,u.Password);
        //            break;
        //        }
        //    }
        //    ;
        //    return Ok();
        //}

    }
}