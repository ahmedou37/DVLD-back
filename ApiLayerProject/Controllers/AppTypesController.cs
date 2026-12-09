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
    public class AppTypesController : ApiController
    {
        public List<AppType> Get()
        {
            return AppTypesService.FindAllAppTypes();
        }

        public IHttpActionResult Get(int id)
        {
            if (id < 1) { return BadRequest(); }

            return Ok(AppTypesService.FindByID(id));
        }

        [MyAuthorize(Roles = "admin")]
        public IHttpActionResult Put(int id, [FromBody] AppType appType)
        {
            Debug.WriteLine("callleeed ...: " );
            if (id < 1) { return BadRequest(); }

            return Ok(AppTypesService.UpdateAppType(id, appType));
        }

        [HttpGet]
        [Route("api/appTypes/fees")]
        public IHttpActionResult GetTestTypeFees([FromUri] int appTypeID)
        {
            if (appTypeID < 1) { return BadRequest(); }

            return Ok(AppTypesService.GetAppTypeFees(appTypeID));
        }

        [HttpGet]
        [Route("api/appTypes/title")]
        public IHttpActionResult GetAppTypeTitle([FromUri] int appTypeID)
        {
            if (appTypeID < 1) { return BadRequest(); }

            return Ok(AppTypesService.GetAppTypeTitle(appTypeID));
        }

    }
}