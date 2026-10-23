using BisnessLayerProject;
using ModelProject;
using System.Collections.Generic;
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
            if (!ModelState.IsValid) { return BadRequest(); }

            int driverID = DriverService.AddDriver(personID);
            if (driverID == 0) { return InternalServerError(); }

            return Ok(driverID);
        }

        // GET api/drivers/getByPersonID/5
        [Route("api/drivers/getByPersonID/{personID}")]
        [HttpGet]
        public IHttpActionResult GetDriverIDByPersonID(int personID)
        {
            if (personID < 1) { return BadRequest(); }

            return Ok(DriverService.getDriverIDByPersonID(personID));
        }
    }
}