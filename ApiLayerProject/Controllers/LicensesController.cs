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
    public class LicensesController : BaseController
    {


        [Route("api/licenses/{licenseID:int}")]
        [HttpGet]
        public IHttpActionResult Get(int licenseID)
        {
            Debug.WriteLine("callled");
            if (licenseID < 1) { return BadRequest(); }
            return Ok(LicenseService.FindLicenseByID(licenseID));
        }

        // POST api/<controller>
        [Route("api/licenses")]
        [HttpPost]
        public IHttpActionResult AddLicense([FromUri] int localDLAppID , [FromUri] string Note = null)
        {
            if (localDLAppID < 1) { return BadRequest(); };

            int userID = CurrentUserId;
            if (userID == 0) return Unauthorized();

            int licenseId = LicenseService.AddLicense(localDLAppID, userID, Note);
            if (licenseId == 0) { return InternalServerError(); }
            return Ok(licenseId);
        }

        // PUT api/<controller>/5
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<controller>/5
        public void Delete(int id)
        {
        }



        [Route("api/licenses/byAppID/{appID:int}")]
        [HttpGet]
        public IHttpActionResult FindLicenseByAppID(int appID)
        {
            if (appID < 1) { return BadRequest(); }

            LicenseModel license = LicenseService.FindLicenseByAppID(appID);
            if (license == null || license.LicenseID == 0) { return NotFound(); }

            return Ok(license);
        }
        [Route("api/licenses/byLocalDLAppID/{appID:int}")]
        [HttpGet]
        public IHttpActionResult FindLicenseByLocalDLAppID(int appID)
        {
            if (appID < 1) { return BadRequest(); }
            
            LicenseModel license = LicenseService.FindLicenseByLocalDLAppID(appID);
            if (license == null || license.LicenseID == 0) { return NotFound(); }

            return Ok(license);
        }

        [Route("api/licenses/byPersonID/{personID:int}")]
        [HttpGet]
        public IHttpActionResult FindLicensesByPersonID(int personID)
        {
            if (personID < 1) { return BadRequest(); }

            return Ok(LicenseService.FindLicensesByPersonID(personID));
        }

        [Route("api/licenses/isLicenseExpired/{licenseID:int}")]
        [HttpGet]
        public IHttpActionResult IsLicenseExpired(int licenseID)
        {
            if (licenseID < 1) { return BadRequest(); }

            return Ok(LicenseService.IsLicenseExpired(licenseID));
        }


        //license classes
        [Route("api/licenses/licenseClasses")]
        [HttpGet]
        public List<licenseClass> getAllLicenseClasses()
        {
            return LicenseService.getAllLicenseClasses();
        }

        [Route("api/licenses/licenseClasses/{licenseClassID:int}")]
        [HttpGet]
        public licenseClass getLicenseClasseByID(int licenseClassID)
        {
            return LicenseService.getLicenseClasseByID(licenseClassID);
        }

        [Route("api/licenses/licenseClasses/getFees/{licenseClassID:int}")]
        [HttpGet]
        public IHttpActionResult GetLicenseClassFees(int licenseClassID)
        {
            if (licenseClassID < 1) { return BadRequest(); }

            return Ok(LicenseService.GetLicenseClassFees(licenseClassID));
        }


        //internationals
        [Route("api/licenses/internationals")]
        [HttpGet]
        public IHttpActionResult FindAllInternationalLicenses()
        {
            return Ok(LicenseService.FindAllInternationalLicenses());
        }

        [Route("api/licenses/internationals")]
        [HttpPost]
        public IHttpActionResult AddInternationalLicense([FromUri] int licenseID)
        {
            if (licenseID < 0) { return BadRequest(); }

            int userID = CurrentUserId;
            if (userID == 0) return Unauthorized();

            List<int> ids = LicenseService.AddInternationalLicense(licenseID, userID);
            if (ids == new List<int> { 0, 0 }) { return InternalServerError(); }

            return Ok(ids);
        }

        [Route("api/licenses/internationals/{intAppID:int}")]
        [HttpGet]
        public IHttpActionResult FindInternationalLicenseByID(int intAppID)
        {
            if (intAppID < 1) { return BadRequest(); }

            InternationalLicenseModel license = LicenseService.FindInternationalLicenseByID(intAppID);
            if (license == null || license.InternationalLicenseID == 0) { return NotFound(); }
            return Ok(license);
        }


        [Route("api/licenses/internationals/byAppID/{appID:int}")]
        [HttpGet]
        public IHttpActionResult FindInternationalLicenseByAppID(int appID)
        {
            if (appID < 1) { return BadRequest(); }

            InternationalLicenseModel license = LicenseService.FindInternationalLicenseByAppID(appID);
            if (license == null || license.InternationalLicenseID == 0) { return NotFound(); }

            return Ok(license);
        }

        [Route("api/licenses/internationals/byPersonID/{personID:int}")]
        [HttpGet]
        public IHttpActionResult FindInternationalLicensesByPersonID(int personID)
        {
            if (personID < 1) { return BadRequest(); }

            return Ok(LicenseService.FindInternationalLicensesByPersonID(personID));
        }

        [Route("api/licenses/internationals/doesPersonHasActiveIntLicense")]
        [HttpPost]
        public IHttpActionResult doesPersonHasActiveIntLicense([FromUri] int personID)
        {
            if (personID < 0) { return BadRequest(); }
            // if (!ModelState.IsValid) { return BadRequest(); }

            return Ok(LicenseService.doesPersonHasActiveIntLicense(personID)); ;
        }

        [Route("api/licenses/getPersonID/{licenseID:int}")]
        [HttpGet]
        public IHttpActionResult getPersonIDByLicenseID(int licenseID)
        {
            if (licenseID < 1) { return BadRequest(); }

            return Ok(LicenseService.getPersonIDByLicenseID(licenseID));
        }

        [Route("api/licenses/renew")]
        [HttpPost]
        public IHttpActionResult RenewLicense([FromUri] int licenseID, [FromUri] string Notes = null)
        {

            if (licenseID < 1) { return BadRequest(); }

            int userID = CurrentUserId;
            if (userID == 0) return Unauthorized();

            List<int> ids = LicenseService.RenewLicense(licenseID, userID, Notes);

            if (ids == null || ids.SequenceEqual(new List<int> { 0, 0 } ))
                return InternalServerError();
            return Ok(ids);
        }

        [Route("api/licenses/replacement-for-damage")]
        [HttpPost]
        public IHttpActionResult ReplacementForDamageLicense([FromUri] int licenseID)
        {
            if (licenseID < 1) { return BadRequest(); }

            int userID = CurrentUserId;
            if (userID == 0) return Unauthorized();

            List<int> ids = LicenseService.ReplacementForDamageLicense(licenseID, userID);

            if (ids == null || ids.SequenceEqual(new List<int> { 0, 0 }))
                return InternalServerError();
            return Ok(ids);
        }

        [Route("api/licenses/replacement-for-lost")]
        [HttpPost]
        public IHttpActionResult ReplacementForLostLicense([FromUri] int licenseID)
        {
            if (licenseID < 1) { return BadRequest(); }

            int userID = CurrentUserId;
            if (userID == 0) return Unauthorized();

            List<int> ids = LicenseService.ReplacementForLostLicense(licenseID,userID);

            if (ids == null || ids.SequenceEqual(new List<int> { 0, 0 }))
                return InternalServerError();

            return Ok(ids);
        }

        [Route("api/licenses/detain")]
        [HttpPost]
        public IHttpActionResult DetainLicense([FromUri] int licenseID , [FromUri] decimal finesFees)
        {
            if (licenseID < 1) { return BadRequest(); }
            
            int userID = CurrentUserId;
            if (userID == 0) return Unauthorized();

            int detainID = LicenseService.DetainLicense(licenseID, userID, finesFees);

            if (detainID == 0)
                return InternalServerError();
            return Ok(detainID);
        }

        [Route("api/licenses/release")]
        [HttpPost]
        public IHttpActionResult ReleaseLicense([FromUri] int detainID)
        {
            if (detainID < 1) { return BadRequest(); }

            int userID = CurrentUserId;
                if (userID == 0) return Unauthorized();

            int releaseAppID = LicenseService.ReleaseLicense(detainID, userID);

            if (releaseAppID==0)
                return InternalServerError();
            return Ok(detainID);
        }

        [Route("api/licenses/detainedLicenses")]
        [HttpGet]
        public IHttpActionResult FindAllDetainedLicenses()
        {
            return Ok(LicenseService.FindAllDetainedLicenses());
        }

        [Route("api/licenses/detainedLicenses/{detainID:int}")]
        [HttpGet]
        public IHttpActionResult FindDetainedLicenseByID(int detainID)
        {
            return Ok(LicenseService.FindDetainedLicenseByID(detainID));
        }

        [Route("api/licenses/detainedLicenses/byLicenseID/{licenseID:int}")]
        [HttpGet]
        public IHttpActionResult FindDetainedLicenseByLicenseID(int licenseID)
        {
            return Ok(LicenseService.FindDetainedLicenseByLicenseID(licenseID));
        }
        
    }


}


