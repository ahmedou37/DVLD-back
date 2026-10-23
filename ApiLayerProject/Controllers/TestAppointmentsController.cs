using BisnessLayerProject;
using ModelProject;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Web.Http;

namespace ApiLayerProject
{
    public class TestAppointmentsController : ApiController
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
        //[Route("add")]
        public IHttpActionResult AddTestAppointment([FromBody] TestAppointment appointment)
        {
            Debug.WriteLine("called");
            if (!ModelState.IsValid || !TestAppointmentService.CheckTestAppointment(appointment)) { return BadRequest(); }
            if (UserService.CurrentUser.UserId == 0)
            {
                return BadRequest("no user login ");
            }
            Debug.WriteLine("called1");
            if (TestAppointmentService.DoesLocalDlAppContainsAppointmentType(appointment))
            {
                return BadRequest("the Application Already has a Test Appointment of this type");
            }
            Debug.WriteLine("called2");
            if (!TestAppointmentService.IsTestAppointmentValid(appointment))
            {
                return BadRequest("Test Appointment Type isn't valid for this Application");
            }
            Debug.WriteLine("reached ");
            if (TestAppointmentService.AddTestAppointment(appointment) == 0) { return InternalServerError(); }

            return Created("api/<controller>/{appointment.appointmentID}", "appointment added");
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
        //not found , ok , bad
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

            return Ok(TestAppointmentService.DoesItHasPassedTest(localDLAppID, testTypeID));
        }

        // POST api/testappointments/taketest
        [HttpPost]
        [Route("api/testappointments/taketest")]
        public IHttpActionResult TakeTest([FromBody] TestAppointment appointment,
                                          [FromUri] bool isPassed,
                                          [FromUri] string Note = "")
        {
            Debug.WriteLine("is passed controller : " + isPassed);
            // if (!ModelState.IsValid || !TestAppointmentService.CheckTestAppointment(appointment)) { return BadRequest(); }
            if (!TestAppointmentService.IsTestAppointmentExiste(appointment.TestAppointmentID)) { return NotFound(); }
            Debug.WriteLine("here 2");
            int newID = TestAppointmentService.TakeTest(appointment, isPassed, Note);
            Debug.WriteLine("here 3");
            if (newID == 0) { return BadRequest(); }
            Debug.WriteLine("here 1");
            return Ok(newID);
        }


        // POST api/testappointments/retaketest
        [HttpPost]
        [Route("api/testappointments/retaketest")]
        public IHttpActionResult RetakeTest([FromUri] int TestAppointmentID,
                                            [FromUri] int PersonID,
                                            [FromBody] DateTime appointmentDate)
        {
            Debug.WriteLine("called retake  "+appointmentDate);
            // if (!ModelState.IsValid || !TestAppointmentService.CheckTestAppointment(appointment)) { return BadRequest(); }
            if (PersonID < 1 || TestAppointmentID < 1) { return BadRequest(); }
            if (!TestAppointmentService.IsTestAppointmentExiste(TestAppointmentID)) { return NotFound(); }
            Debug.WriteLine("here 1");
            int newID = TestAppointmentService.RetakeTest(TestAppointmentID, PersonID , appointmentDate);
            Debug.WriteLine("here 2 "+newID);
            if (newID == 0) { return BadRequest(); }

            return Ok(newID);
        }

        // GET api/testappointments/containsappointmenttype
        [HttpGet]
        [Route("api/testappointments/containsappointmenttype")]
        public IHttpActionResult DoesLocalDlAppContainsAppointmentType([FromUri] int localDLAppID,
                                                                       [FromUri] int testTypeID)
        {
            if (localDLAppID < 1) { return BadRequest(); }
            if (testTypeID < 1) { return BadRequest(); }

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
            Debug.WriteLine("calledd");
            if (localDLAppID < 1) { return BadRequest(); }
            if (testTypeID < 1) { return BadRequest(); }

            return Ok(TestAppointmentService.CountLockedAppointments(localDLAppID, testTypeID));
        }


    }
}