using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using BisnessLayerProject;
using ModelProject;

namespace ApiLayerProject.Controllers
{
    public class CountriesController : ApiController
    {
        public IHttpActionResult Get()
        {
            return Ok(CountryService.getAllCountries());
        }

        [Route("api/countries/personID/{PersonID}")]
        [HttpGet]
        public IHttpActionResult getPersonCountry([FromUri] int PersonID)
        {
            return Ok(CountryService.getPersonCountry(PersonID));
        }
    }
}