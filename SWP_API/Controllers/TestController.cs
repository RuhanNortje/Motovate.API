using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

namespace SWP_API.Controllers
{
    [Authorize]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class TestController : ApiController
    {
        // GET: api/Test
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }



        //public void GetWithContinueCode()
        //{
        //    var result = new string[] { "TestValue1", "TestValue2" };

        //    // Send response to client
        //    var response = HttpContext.Current.Response;
        //    response.ContentType = "application/json";
        //    response.Write(JsonConvert.SerializeObject(result));
        //    response.Flush();

        //    // Function continues executing here
        //    System.Diagnostics.Debug.WriteLine("Response sent, continuing execution...");

        //    // Your additional code here
        //    //DoAdditionalWork();

        //    // More code can execute
        //    System.Diagnostics.Debug.WriteLine("Additional work completed");

        //}
        [HttpGet]
        public IHttpActionResult GetWithContinueCode()
        {
            var result = new string[] { "TestValue1", "TestValue2" };

            // Send response first by returning it
            var response = Ok(result);

            Task.Run(() => {
                System.Diagnostics.Debug.WriteLine(DateTime.Now);
                System.Diagnostics.Debug.WriteLine("Response sent, continuing execution...");
                // Your additional work here
                DoAdditionalWork();
                System.Diagnostics.Debug.WriteLine(DateTime.Now);
                System.Diagnostics.Debug.WriteLine("Additional work completed");
            });

            System.Diagnostics.Debug.WriteLine(DateTime.Now);
            System.Diagnostics.Debug.WriteLine("Before Response");
            return response;
        }

        private void DoAdditionalWork()
        {
            System.Threading.Thread.Sleep(20000);
            System.Diagnostics.Debug.WriteLine(DateTime.Now);
            System.Diagnostics.Debug.WriteLine("In Additonal Worker");
           
            string  str = "additonal testing string";

        }

        // GET: api/Test/5
        public string Get(int id)
        {
            return "value";
        }

        // POST: api/Test
        public string Post([FromBody]string value)
        {
            return value;
        }

        // PUT: api/Test/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/Test/5
        public void Delete(int id)
        {
        }
    }
}
