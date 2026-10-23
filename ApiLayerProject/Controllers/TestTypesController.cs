using BisnessLayerProject;
using ModelProject;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ApiLayerProject
{
    public class TestTypesController : ApiController
    {
        public List<testType> Get()
        {
            return TestTypesService.FindAllTestTypes();
        }
        public IHttpActionResult Get(int id)
        {
            if (id < 1) { return BadRequest(); }

            return Ok(TestTypesService.FindByID(id));
        }

        public IHttpActionResult Put(int id, [FromBody] testType testType)
        {
            Debug.WriteLine("callleeed ...: ");
            if (id < 1) { return BadRequest(); }
            bool isUpdated = TestTypesService.UpdateTestType(id, testType);
            return Ok(isUpdated);
        }

        [HttpGet]
        [Route("api/testTypes/fees")]
        public IHttpActionResult GetTestTypeFees([FromUri] int testTypeID)
        {
            if (testTypeID < 1) { return BadRequest(); }

            return Ok(TestTypesService.GetTestTypeFees(testTypeID));
        }

       
    }
}