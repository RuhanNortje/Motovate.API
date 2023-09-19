using SWP_API.BL;
using SWP_API.DAL;
using SWP_API.Models;
using SWP_API.MuleSoft.RequestObjects;
using SWP_API.MuleSoft.ResponseObjects;
using SWP_API.Shared.Handlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Description;
using System.Web.Mvc;

namespace SWP_API.Controllers
{
    public class VehiclesController : Controller
    {
        // GET: Vehicles
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public VB_VEHICLES GetVehicle(int id)
        {
            return new VB_VEHICLES();
        }

        [HttpGet]
        public async Task<JsonResult> GetAvailableVehicles()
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

                return Json(vehicles, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {

                throw;
            }

          

        }

        [HttpGet]
        public VB_VEHICLES GetDealerVehicles(int vehicleID, DateTime selectedtime)
        {
            return new VB_VEHICLES();
        }

        [ResponseType(typeof(BrandResponse))]
        [HttpGet]
        public async Task<JsonResult> GetVehicleModelByBrand(BrandRequest brand)
        {

            BrandResponse brandResponse = new BrandResponse();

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
                        var vehicleModel = all_vehicleModels.FirstOrDefault(x => x.ID == dealerVehicle.MODEL_ID && x.BRAND.ToLower() == brand.brandname.ToLower());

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

                brandResponse.vehicleDetail = vehicles;
                brandResponse.success = true;

                return Json(brandResponse, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                brandResponse.success = false;
                return Json(brandResponse, JsonRequestBehavior.AllowGet);
            }

          
        }
    }
}