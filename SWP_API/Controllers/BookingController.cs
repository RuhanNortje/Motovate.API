using Newtonsoft.Json;
using Swashbuckle.Swagger;
using SWP_API.BL;
using SWP_API.Methods;
using SWP_API.Models;
using SWP_API.MuleSoft;
using SWP_API.MuleSoft.RequestObjects;
using SWP_API.MuleSoft.ResponseObjects;
using SWP_API.Shared.Extensions;
using SWP_API.Shared.Handlers;
using SWP_API.Shared.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using static SWP_API.Models.LeadsDto;

namespace SWP_API.Controllers
{
    public class BookingController : ApiController
    {

        [ResponseType(typeof(BookingResponse))]
        [HttpPost]
        public async Task<IHttpActionResult> MakeBooking([FromBody] BookingCreateRequest bookingCreateRequest)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                string requestString = "";
                try
                {

                    string ErrorMessage = "";
                    if (JsonPropertyValidator<BookingCreateRequest>.ValidateObj(bookingCreateRequest, out ErrorMessage))
                    {
                        requestString = JsonConvert.SerializeObject(bookingCreateRequest);
                    }
                    else
                    {
                        return BadRequest($@"Json object validation failed. {ErrorMessage}");
                    }
                }
                catch (Exception ex)
                {
                    return BadRequest($@"Unable to serialize json object. {ex.Message}");
                }

                var log = await SharedMethods.DoAPILog(new SWP_API_LogDto()
                {
                    Controller_Name = "Leads",
                    Controller_Function = "SubmitLead",
                    //  From_IdIntegration = IntegrationID, 
                    FullRequest = requestString,
                });

                if (log?.ID > 0)
                {
                    VB_BookingLogic logic = new VB_BookingLogic();
                    BookingResponse response = await logic.CreateBooking(bookingCreateRequest);

                    log.FullResponse = $@"Status:{response.Status}|Message:{response.Message}|SWP_Booking_ID:{response.Booking_ID}";
                    log = await SharedMethods.DoAPILog(log);

                    return Ok(response);
                }
                else
                {
                    return InternalServerError();


                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return InternalServerError(ex);
            }
        }
    }
}