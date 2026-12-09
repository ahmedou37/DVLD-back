using BisnessLayerProject;
using ModelProject;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;

namespace ApiLayerProject.Controllers
{
    public class LocalDLAppsController : BaseController
    {
        public List<LocalDLAppDTO> Get()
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
        public IHttpActionResult AddLocalDLApp([FromBody] LocalDLApp app )
        {
            if (AppService.DoesPersoneAlreadyHadLDAppType(app.PersonID, app.LicenseClassID))
            {
                return BadRequest("Peron Already Has An Active Application of this class");
            }
            if (AppService.DoesPersonHasActiveLicenseType(app.PersonID, app.LicenseClassID))
            {
                return BadRequest("Person Already Has An Active License of this class");
            }
            int userID = CurrentUserId;
            if (userID == 0) return Unauthorized();

            int appID = AppService.AddLocalDLApp(app,userID);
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
        public IHttpActionResult Delete(int id)
        {
            if (id < 1) { return BadRequest(); }
            if (!AppService.IsLocalDLAppExiste(id)) { return NotFound(); }
            if (AppService.DoesLocalDLAppHasAppointment(id)) { return BadRequest(); }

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

        [HttpGet]
        [Route("api/localDLApps/doesAppHasAppointments/{localDLAppID:int}")]
        public IHttpActionResult DoesLocalDLAppHasAppointment(int localDLAppID)
        {
            if (localDLAppID < 1) { return BadRequest(); }

            return Ok(AppService.DoesLocalDLAppHasAppointment(localDLAppID));
        }

    }
}