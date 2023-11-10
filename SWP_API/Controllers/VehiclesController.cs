using Newtonsoft.Json;
using Swashbuckle.Swagger;
using SWP_API.BL;
using SWP_API.DAL;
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
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace SWP_API.Controllers
{
    public class VehiclesController : ApiController
    {

        [Authorize]
        [HttpGet]
        public async Task<IHttpActionResult> GetAvailableVehicles()
        {

            try
            {
                List<VehicleDetail> vehicles = new List<VehicleDetail>();

                VB_VEHICLESLogic vB_VEHICLESLogic = new VB_VEHICLESLogic();
                VB_VEHICLE_MODEL_MMLogic vB_VEHICLE_MODEL_MMLogic = new VB_VEHICLE_MODEL_MMLogic();
                {
                    var all_dealerVehicles = await vB_VEHICLESLogic.GetVEHICLESByModel();
                    var all_vehicleModels = await vB_VEHICLE_MODEL_MMLogic.GetAllVehicleModels();

                    foreach (var dealerVehicle in all_dealerVehicles)
                    {
                        var vehicleModel = all_vehicleModels.FirstOrDefault(x => x.ID == dealerVehicle.MODEL_ID);

                        if (vehicleModel != null)
                        {
                            VehicleDetail vehicleDetail = new VehicleDetail();
                            vehicleDetail.Vehicle_ID = dealerVehicle.ID;
                            vehicleDetail.DealerID = dealerVehicle.DEALER_ID;
                            vehicleDetail.REGISTRATION = dealerVehicle.REG_NR;
                            vehicleDetail.MAKE = vehicleModel.BRAND;
                            vehicleDetail.MODEL = vehicleModel.MODEL_DESC;
                            vehicleDetail.modelId = vehicleModel.ID;

                            vehicles.Add(vehicleDetail);
                        }
                    }

                }

                return Ok(vehicles);
            }
            catch (Exception)
            {

                throw;
            }

          

        }

        [Authorize]
        [ResponseType(typeof(VehicleResponse))]
        [HttpGet]
        public async Task<IHttpActionResult> GetVehicleModelByBrand(BrandRequest brand)
        {

            VehicleResponse brandResponse = new VehicleResponse();

            try
            {
                if(brand.brandname == null || brand.brandname == "")
                {
                    brandResponse.success = false;
                    brandResponse.message = "Brand name cannot be null";

                    return Ok(brandResponse);
                }

                if(brand.dealerID == null)
                {
                    brandResponse.success = false;
                    brandResponse.message = "Dealer ID cannot be null";

                    return Ok(brandResponse);
                }   


                List<VehicleDetail> vehicles = new List<VehicleDetail>();
                DealerLogic dealerLogic = new DealerLogic();
                VB_VEHICLESLogic vB_VEHICLESLogic = new VB_VEHICLESLogic();
                VB_VEHICLE_MODEL_MMLogic vB_VEHICLE_MODEL_MMLogic = new VB_VEHICLE_MODEL_MMLogic();
                { 
                    var dealers = await dealerLogic.GetByDealerID(new DealerDto() { DEALER_ID = (int)brand.dealerID });
                    var all_dealerVehicles = await vB_VEHICLESLogic.GetAllVehiclesByDealerID((int)brand.dealerID);
                    var all_vehicleModels = await vB_VEHICLE_MODEL_MMLogic.GetAllVehicleModels();

                    foreach (var dealerVehicle in all_dealerVehicles)
                    {
                        var vehicleModel = all_vehicleModels.FirstOrDefault(x => x.ID == dealerVehicle.MODEL_ID && x.BRAND.ToLower() == brand.brandname.ToLower());

                        if (vehicleModel != null)
                        {
                            VehicleDetail vehicleDetail = new VehicleDetail();
                            vehicleDetail.Vehicle_ID = dealerVehicle.ID;
                            vehicleDetail.DealerID = dealerVehicle.DEALER_ID;
                            vehicleDetail.REGISTRATION = dealerVehicle.REG_NR;
                            vehicleDetail.dealer_name = dealers.DEALER_NAME;
                            vehicleDetail.MAKE = vehicleModel.BRAND;
                            vehicleDetail.MODEL = vehicleModel.MODEL_DESC; 
                            vehicleDetail.modelId = vehicleModel.ID;

                            vehicles.Add(vehicleDetail);
                        }
                    }

                }

                brandResponse.vehicleDetail = vehicles;
                brandResponse.success = true;

                return Json(brandResponse);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                brandResponse.success = false;
                return InternalServerError();
            }

          
        }

        //get all vehicles without providing a dealer ID
        [Authorize]
        [ResponseType(typeof(DealerBrandModelsResponse))]
        [HttpGet]
        public async Task<IHttpActionResult> GetAllDealerBrandModels()
        {
            try
            {
                DealerBrandModelsResponse response = new DealerBrandModelsResponse()
                {
                    DealerBrandModel = new List<Dealerbandmodel>()
                };

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var log = await SharedMethods.DoAPILog(new SWP_API_LogDto()
                {
                    Controller_Name = "Vehicles",
                    Controller_Function = "GetAllDealerBrandModels",
                });

                if (log?.ID > 0)
                {
                    DealerLogic logic = new DealerLogic();
                    VB_VEHICLESLogic vB_VEHICLESLogic = new VB_VEHICLESLogic();
                    using (VB_VEHICLE_MODEL_MMLogic vB_VEHICLE_MODEL_MMLogic = new VB_VEHICLE_MODEL_MMLogic())
                    {
                        var dealers = await logic.GetDealers();
                     
                        foreach (var dealer in dealers.Dealer)
                        {
                            Dealerbandmodel dealerbandmodel = new Dealerbandmodel();
                            var all_dealerVehicles = await vB_VEHICLESLogic.GetAllVehiclesByDealerID(dealer.dealerID);
                            var all_vehicleModels = await vB_VEHICLE_MODEL_MMLogic.GetAllVehicleModels();

                            if (all_dealerVehicles != null)
                            {
                                var vehicles = all_dealerVehicles
                               .Where(dv => all_vehicleModels.Any(vm => vm.ID == dv.MODEL_ID))
                               .Select(dv => new VehicleBrand
                               {
                                   brand = all_vehicleModels.First(vm => vm.ID == dv.MODEL_ID).BRAND,
                                   model = all_vehicleModels.First(vm => vm.ID == dv.MODEL_ID).MODEL_DESC
                               })
                               .ToList();

                               dealerbandmodel.dealer = dealer;
                               dealerbandmodel.vehicleDetail = vehicles;

                                response.DealerBrandModel.Add(dealerbandmodel);
                            }
                          
                        
                        }
                    }
                    response.success = true;
                    response.message = "Request was successfull";
                    string status = response.success ? "Success" : "Failed";    
                    log.FullResponse = $@"Status:{status}|Message:{response.message}| GetAllDealerBrandModels";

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


        [ResponseType(typeof(VehicleResponse))]
        [HttpGet]
        public async Task<IHttpActionResult> GetDealerAvailableVehicles(DealerVehicleRequest dealerVehicleRequest)
        {

            VehicleResponse brandResponse = new VehicleResponse();

            try
            {

                if (dealerVehicleRequest.dateselect.Date < DateTime.UtcNow.Date)
                {
                    brandResponse.success = false;
                    brandResponse.message = "Start date or End date cannot be in the past";

                    return Ok(brandResponse);
                }

                List<VehicleDetail> vehicles = new List<VehicleDetail>();

                VB_VEHICLESLogic vB_VEHICLESLogic = new VB_VEHICLESLogic();   
                DealerLogic dealerLogic = new DealerLogic();
                VB_VEHICLE_MODEL_MMLogic vB_VEHICLE_MODEL_MMLogic = new VB_VEHICLE_MODEL_MMLogic();
                {
                    var dealers = await dealerLogic.GetDealers();
                    var all_dealerVehicles = await vB_VEHICLESLogic.GetAvailableVehiclesByDate(dealerVehicleRequest.dateselect, dealerVehicleRequest.dealerID);
                    var all_vehicleModels = await vB_VEHICLE_MODEL_MMLogic.GetAllVehicleModels();

                    foreach (var dealerVehicle in all_dealerVehicles)
                    {
                        var vehicleModel = all_vehicleModels.FirstOrDefault(x => x.ID == dealerVehicle.MODEL_ID);

                        if (vehicleModel != null)
                        {
                            VehicleDetail vehicleDetail = new VehicleDetail();
                            vehicleDetail.Vehicle_ID = dealerVehicle.ID;
                            vehicleDetail.DealerID = dealerVehicle.DEALER_ID;
                            vehicleDetail.dealer_name = dealers.Dealer[0].dealerName; //dealers.Dealer.FirstOrDefault(x => x.dealerID == dealerVehicle.DEALER_ID).dealerName;  
                            vehicleDetail.REGISTRATION = dealerVehicle.REG_NR;
                            vehicleDetail.MAKE = vehicleModel.BRAND;
                            vehicleDetail.MODEL = vehicleModel.MODEL_DESC;
                            vehicleDetail.modelId = vehicleModel.ID;

                            vehicles.Add(vehicleDetail);
                        }
                    }

                }

                brandResponse.vehicleDetail = vehicles;
                brandResponse.success = true;

                return Ok(brandResponse);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                brandResponse.success = false;
                return InternalServerError();
            }   
        }


        [ResponseType(typeof(VehicleTimeResponse))]
        [HttpGet]
        public async Task<IHttpActionResult> GetVehicleTimeSlot(VehicleTimeRequest vehicleTimeRequest)
        {

            VehicleTimeResponse vehicleTimeResponses = new VehicleTimeResponse();
            try
            {
                //should be current date or future date
                if(vehicleTimeRequest.selectDate < DateTime.UtcNow.Date)
                {
                    vehicleTimeResponses.message = "Past date not applicable";
                    vehicleTimeResponses.success = false;

                    return NotFound();
                }

                
                List<TimePeriod_hours> timePeriod_HoursList = new List<TimePeriod_hours>();
                VehicleDetail vehicleDetail = new VehicleDetail();

                VB_VEHICLE_MODEL_MMLogic vehicleModelLogic = new VB_VEHICLE_MODEL_MMLogic();
                VB_BookingLogic bookingLogic = new VB_BookingLogic();
                DealerLogic dealerLogic = new DealerLogic();
                VB_VEHICLESLogic vehicleLogic = new VB_VEHICLESLogic();
                {

                    VB_VEHICLESDto vehicle = await vehicleLogic.GetVehicleByID(vehicleTimeRequest.vehicleID);

                    if (vehicle != null)
                    {
                        DealerDto dealer = await dealerLogic.GetByDealerID(new DealerDto() { DEALER_ID = vehicle.DEALER_ID });   
                        VB_VEHICLE_MODEL_MMDto vehicleModel = await vehicleModelLogic.GetVehicleModelByID(vehicle.MODEL_ID);
                        if (vehicleModel != null) 
                        {
                                vehicleDetail.Vehicle_ID = vehicle.ID;
                                vehicleDetail.DealerID = vehicle.DEALER_ID;
                                vehicleDetail.dealer_name = dealer.DEALER_NAME;
                                vehicleDetail.REGISTRATION = vehicle.REG_NR;
                                vehicleDetail.MAKE = vehicleModel.BRAND;
                                vehicleDetail.MODEL = vehicleModel.MODEL_DESC;
                                vehicleDetail.modelId = vehicleModel.ID;

                                vehicleTimeResponses.Vehicle = vehicleDetail;   
                            
                            #region Get Time Slots

                            //get all booking for selected date for vehicle
                            List<VB_BOOKINGSDto> vB_BOOKINGSDtos = await bookingLogic.GetVehicleBooking(vehicle.ID , vehicle.DEALER_ID, vehicleTimeRequest.selectDate);

                            //if selected date is today, remove all bookings that have already passed
                            if(vehicleTimeRequest.selectDate.Date == DateTime.UtcNow.Date)
                            {
                                if(vB_BOOKINGSDtos != null)
                                vB_BOOKINGSDtos.Remove(vB_BOOKINGSDtos.FirstOrDefault(x => x.END_DATE.TimeOfDay < DateTime.Now.TimeOfDay));

                            }

                            if (vB_BOOKINGSDtos != null)
                            {
                                

                                foreach (var item in vB_BOOKINGSDtos)
                                {
                                    TimePeriod_hours timePeriod_ = new TimePeriod_hours() { 
                                       Begin = item.START_DATE.TimeOfDay,
                                       End = item.END_DATE.TimeOfDay
                                    };
                                  

                                    timePeriod_HoursList.Add(timePeriod_);
                                }

                                vehicleTimeResponses.Timeslots = await bookingLogic.GetAvailableHours(timePeriod_HoursList, vehicleTimeRequest.selectDate.Date);   

                            }
                            else
                            {
                                //if no bookings for selected date, but date is today, return current time as end time
                                if (timePeriod_HoursList != null)
                                {
                                    vehicleTimeResponses.Timeslots = await bookingLogic.GetAvailableHours(timePeriod_HoursList, vehicleTimeRequest.selectDate.Date);
                                }
                                else //if no bookings for selected date, and date is not today, return all hours
                                {
                                    vehicleTimeResponses.Timeslots = await bookingLogic.GetAvailableHours(null, vehicleTimeRequest.selectDate.Date);

                                }
                                
                            }


                            #endregion

                        }

                    }
                    else
                    {
                        vehicleTimeResponses.message = "Vehicle not found";
                        vehicleTimeResponses.success = false;

                        return NotFound();

                    }

                    vehicleTimeResponses.success = true;
                    return Ok(vehicleTimeResponses);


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