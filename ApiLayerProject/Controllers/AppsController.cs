using BisnessLayerProject;
using ModelProject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ApiLayerProject.Controllers
{
    public class AppsController : ApiController
    {
        // GET api/<controller>
        public IEnumerable<Application> Get()       
        {
            return AppService.FindAllApplications();
        }

        // GET api/<controller>/5
        public Application Get(int id)
        {
            return AppService.FindAppByID(id);
        }

        // POST api/<controller>
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<controller>/5
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<controller>/5
        public void Delete(int id)
        {
        }

        [HttpPost]
        [Route("api/apps/cancelApp")]
        public IHttpActionResult SetAppStatusToCancelled([FromUri] int appID)
        {
            return Ok(AppService.SetAppStatusToCancelled(appID));
        }
    }
}