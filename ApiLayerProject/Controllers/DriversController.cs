using BisnessLayerProject;
using ModelProject;
using System.Collections.Generic;
using System.Security.Claims;
using System.Web.Http;

namespace ApiLayerProject.Controllers
{
    public class DriversController : ApiController
    {
        // GET api/drivers
        public IHttpActionResult Get()
        {
            return Ok( DriverService.FindAllDrivers());
        }

        // GET api/drivers/5
        public IHttpActionResult Get(int id)
        {
            if (id < 1) { return BadRequest(); }

            return Ok(DriverService.FindDriverByID(id));
        }

        // POST api/drivers
        [HttpPost]
        public IHttpActionResult AddDriver([FromUri] int personID)
        {
            var principal = User as ClaimsPrincipal;
            var idClaim = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idClaim, out int userID))
                return Unauthorized();

            int driverID = DriverService.AddDriver(personID,userID);
            if (driverID == 0) { return InternalServerError(); }

            return Ok(driverID);
        }

        [Route("api/drivers/getByPersonID/{personID}")]
        [HttpGet]
        public IHttpActionResult GetDriverIDByPersonID(int personID)
        {
            if (personID < 1) { return BadRequest(); }

            return Ok(DriverService.getDriverIDByPersonID(personID));
        }
    }
}