using BisnessLayerProject;
using ModelProject;
using System.Collections.Generic;
using System.Web.Http;

namespace ApiLayerProject.Controllers
{
    public class PeopleController : ApiController
    {
        public List<Person> Get()
        {
            return PersonService.FindAllPeople();
        }

        // GET api/<controller>/5
        public IHttpActionResult Get(int id)
        {
            if (id < 1) { return BadRequest(); }

            return Ok(PersonService.FindByID(id));
        }

        // POST api/<controller>
        [HttpPost]
        //[Route("add")]
        public IHttpActionResult AddPerson([FromBody] Person person)
        {
            if (!ModelState.IsValid) { return BadRequest(); }
            int personID = PersonService.AddPerson(person);
            if (personID==0) { return InternalServerError(); }

            return Ok(personID);
        }

        // PUT api/<controller>/5
        public IHttpActionResult Put(int id, [FromBody] Person person)
        {
            if (id < 1) { return BadRequest(); }
            if (!PersonService.IsPersonExiste(id)) { return NotFound(); }

            return Ok(PersonService.UpdatePerson(id , person));
        }


        // DELETE api/<controller>/5
        public IHttpActionResult Delete(int id)
        {
            if (id < 1) { return BadRequest(); }
            if (!PersonService.IsPersonExiste(id)) { return NotFound(); }

            return Ok(PersonService.DeletePerson(id));
        }

        public IHttpActionResult IsNationalNoExist(int id)
        {
            if (id < 1) { return BadRequest(); }
            if (!PersonService.IsPersonExiste(id)) { return NotFound(); }

            return Ok(PersonService.DeletePerson(id));
        }

        [Route("api/people/isNationalNoExist")]
        [HttpPost]
        public IHttpActionResult IsNationalNoExist([FromBody] string NationalNo)
        {
            return Ok(PersonService.IsNationalNoExist(NationalNo));
        }

        [Route("api/people/byDetainLicenseID/{detainID:int}")]
        [HttpGet]
        public IHttpActionResult FindByDetainLicenseID(int detainID)
        {
            return Ok(PersonService.FindByDetainLicenseID(detainID));
        }

    }
}