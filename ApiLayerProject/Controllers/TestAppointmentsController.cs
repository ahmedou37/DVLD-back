using ApiLayerProject.Controllers;
using BisnessLayerProject;
using ModelProject;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Web.Http;

namespace ApiLayerProject
{
    public class TestAppointmentsController : BaseController
    {
        [HttpGet]
        public List<TestAppointment> Get()
        {
            return TestAppointmentService.FindAllTestAppointments();
        }

        // GET api/<controller>/5
        [HttpGet]
        [Route("api/testAppointments/{id:int}")]
        public IHttpActionResult Get(int id)
        {
            if (id < 1) { return BadRequest(); }

            return Ok(TestAppointmentService.FindByID(id));
        }

        // POST api/<controller>
        [HttpPost]
        public IHttpActionResult AddTestAppointment([FromBody] TestAppointment appointment)
        {

            //if (TestAppointmentService.DoesLocalDlAppContainsAppointmentType(appointment))
            //{
            //    return BadRequest("the Application Already has a Test Appointment of this type");
            //}

            //if (!TestAppointmentService.IsTestAppointmentValid(appointment))
            //{
            //    return BadRequest("Test Appointment Type isn't valid for this Application");
            //}
            
            int userID = CurrentUserId;
            if (userID == 0) return Unauthorized();

            int appointmentID = TestAppointmentService.AddTestAppointment(appointment, userID);
            if (appointmentID==0) { return InternalServerError(); }

            return Ok(appointmentID);
        }

        // PUT api/<controller>/5
        [Route("api/testAppointments/{id:int}")]
        [HttpPut]
        public IHttpActionResult Put(int id, [FromBody] DateTime appointmentDate)
        {
            if (id < 1) { return BadRequest(); }
            if (!TestAppointmentService.IsTestAppointmentExiste(id)) { return NotFound(); }

            if(!TestAppointmentService.UpdateTestAppointment(id,appointmentDate)) { return BadRequest(); }

            return Ok("updated succesfully");
        }


        // DELETE api/<controller>/5
        public IHttpActionResult Delete(int id)
        {
            if (id < 1) { return BadRequest(); }
            if (!TestAppointmentService.IsTestAppointmentExiste(id)) { return NotFound(); }

            return Ok(TestAppointmentService.DeleteTestAppointment(id));
        }

        //get /licenseclassid
        [HttpGet]
        [Route("api/testAppointments/filter")]
        public IHttpActionResult FindByLocalDLAppAndTestType([FromUri] int localDLAppID, [FromUri] int testTypeID)
        {
            if (localDLAppID < 1) { return BadRequest(); }

            return Ok(TestAppointmentService.FindByLocalDLAppAndTestType(localDLAppID, testTypeID));
        }

        [HttpGet]
        [Route("api/testAppointments/getLast")]
        public IHttpActionResult GetLastAppointmentByLocalLAppAndTest([FromUri] int localDLAppID, [FromUri] int testTypeID)
        {
            if (localDLAppID < 1) { return BadRequest(); }

            return Ok(TestAppointmentService.GetLastAppointmentByLocalLAppAndTest(localDLAppID, testTypeID));
        }

        [HttpGet]
        [Route("api/testAppointments/doesItHasNonLockedAppointments")]
        public IHttpActionResult DoesLocalAppHasNonLockedAppointmentsOfTestType([FromUri] int localDLAppID, [FromUri] int testTypeID)
        {
            if (localDLAppID < 1) { return BadRequest(); }

            return Ok(TestAppointmentService.DoesLocalAppHasNonLockedAppointmentsOfTestType(localDLAppID, testTypeID));
        }

        [HttpGet]
        [Route("api/testAppointments/doesItHasPassedTest")]
        public IHttpActionResult DoesItHasPassedTest([FromUri] int localDLAppID, [FromUri] int testTypeID)
        {
            if (localDLAppID < 1) { return BadRequest(); }

            int userID = CurrentUserId;
            if (userID == 0) return Unauthorized();

            return Ok(TestAppointmentService.DoesItHasPassedTest(localDLAppID, testTypeID, userID));
        }

        // POST api/testappointments/taketest
        [HttpPost]
        [Route("api/testappointments/taketest")]
        public IHttpActionResult TakeTest([FromBody] TestAppointment appointment,
                                          [FromUri] bool isPassed,
                                          [FromUri] string Note = "")
        {
            // if (!ModelState.IsValid || !TestAppointmentService.CheckTestAppointment(appointment)) { return BadRequest(); }
            if (!TestAppointmentService.IsTestAppointmentExiste(appointment.TestAppointmentID)) { return NotFound(); }

            int userID = CurrentUserId;
            if (userID == 0) return Unauthorized();

            int newID = TestAppointmentService.TakeTest(appointment, isPassed, Note, userID);

            if (newID == 0) { return BadRequest(); }

            return Ok(newID);
        }


        // POST api/testappointments/retaketest
        [HttpPost]
        [Route("api/testappointments/retaketest")]
        public IHttpActionResult RetakeTest([FromUri] int TestAppointmentID,
                                            [FromUri] int PersonID,
                                            [FromBody] DateTime appointmentDate)
        {
            // if (!ModelState.IsValid || !TestAppointmentService.CheckTestAppointment(appointment)) { return BadRequest(); }
            //if (!TestAppointmentService.IsTestAppointmentExiste(TestAppointmentID)) { return NotFound(); }

            if (PersonID < 1 || TestAppointmentID < 1) { return BadRequest(); }

            int userID = CurrentUserId;
            if (userID == 0) return Unauthorized();

            int newID = TestAppointmentService.RetakeTest(TestAppointmentID, PersonID , appointmentDate ,userID);

            if (newID == 0) { return BadRequest(); }

            return Ok(newID);
        }

        // GET api/testappointments/containsappointmenttype
        [HttpGet]
        [Route("api/testappointments/containsappointmenttype")]
        public IHttpActionResult DoesLocalDlAppContainsAppointmentType([FromUri] int localDLAppID,
                                                                       [FromUri] int testTypeID)
        {
            if (localDLAppID < 1 || testTypeID < 1) { return BadRequest(); }

            var appointment = new TestAppointment
            {
                LocalDrivingLicenseApplicationID = localDLAppID,
                TestTypeID = testTypeID
            };

            return Ok(TestAppointmentService.DoesLocalDlAppContainsAppointmentType(appointment));
        }

        [HttpGet]
        [Route("api/testappointments/countLockeds")]
        public IHttpActionResult CountLockedAppointments([FromUri] int localDLAppID,
                                                         [FromUri] int testTypeID)
        {
            if (localDLAppID < 1 || testTypeID < 1) { return BadRequest(); }

            return Ok(TestAppointmentService.CountLockedAppointments(localDLAppID, testTypeID));
        }


    }
}