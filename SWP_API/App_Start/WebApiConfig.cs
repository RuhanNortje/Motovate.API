using SWP_API.ApiClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace SWP_API
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API configuration and services

            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            //comment back when you want to use the api/v2 route for versioning
            /*
            config.Routes.MapHttpRoute(
              name: "APIv2",
              routeTemplate: "api/v2/{controller}/{action}/{id}",
              defaults: new { id = RouteParameter.Optional }
          );
            */
          //  config.Filters.Add(new BasicAuthenticationAttribute());
            config.Filters.Add(new RequiresHTTPSAttribute());
        }


    }
}
