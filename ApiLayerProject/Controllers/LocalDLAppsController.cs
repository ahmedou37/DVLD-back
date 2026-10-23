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
    public class LocalDLAppsController : ApiController
    {
        public List<LocalDLApp> Get()
        {
            return AppService.FindAllLocalDLApps();
        }

        // GET api/<controller>/5
        public IHttpActionResult Get(int id)
        {
            if (id < 1) { return BadRequest(); }

            return Ok(AppService.FindLocalDLAppByID(id));
        }

        // POST api/<controller>
        [HttpPost]
        //[Route("add")]
        public IHttpActionResult AddLocalDLApp([FromBody] LocalDLApp app )
        {                           
            if (!ModelState.IsValid) { return BadRequest(); }
        
            if (AppService.DoesPersoneAlreadyHadLDAppType(app.PersonID,app.LicenseClassID))
            { 
                return BadRequest("Peron Already has Application of this class");
            }
            int appID = AppService.AddLocalDLApp(app);
            if(appID == 0) { return InternalServerError(); };
            return Ok(appID);
        }

        // PUT api/<controller>/5
        public IHttpActionResult Put(int id, [FromBody] LocalDLApp app)
        {
            if (id < 1) { return BadRequest(); }
            if (!AppService.IsLocalDLAppExiste(id)) { return NotFound(); }

            app.LocalDrivingLicenseApplicationID = id;
            return Ok(AppService.UpdateLocalDLApp( app));
        }


        // DELETE api/<controller>/5
        //not found , ok , bad
        public IHttpActionResult Delete(int id)
        {
            if (id < 1) { return BadRequest(); }
            if (!AppService.IsLocalDLAppExiste(id)) { return NotFound(); }

            return Ok(AppService.DeleteLocalDLApp(id));
        }


        //get /licenseclassid
        [HttpGet]
        [Route("api/localDLApps/licenceClass")]
        public IHttpActionResult FindByLicenseClassID([FromUri] int licenseClassID)
        {
            if (licenseClassID < 1) { return BadRequest(); }

            return Ok(AppService.FindByLicenseClassID(licenseClassID));
        }

        [HttpGet]
        [Route("api/localDLApps/doesPersonHasLicenceClass")]
        public IHttpActionResult FindByLicenseClassID([FromUri] int personID, [FromUri] int classTypeID)
        {
            return Ok(AppService.DoesPersoneAlreadyHadLDAppType(personID,classTypeID));
        }

    }
}