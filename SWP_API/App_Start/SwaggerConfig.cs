using System.Web.Http;
using WebActivatorEx;
using SWP_API;
using Swashbuckle.Application;
using System;

[assembly: PreApplicationStartMethod(typeof(SwaggerConfig), "Register")]

namespace SWP_API
{
    public class SwaggerConfig
    {
        public static void Register()
        {
            var thisAssembly = typeof(SwaggerConfig).Assembly;

            GlobalConfiguration.Configuration
                .EnableSwagger(c =>
                    {
                        
                        c.SingleApiVersion("v1", "SWP_API");
                        c.BasicAuth("basic")
                            .Description("Basic HTTP Authentication");

                    })
                .EnableSwaggerUi(c =>
                {
                    c.InjectJavaScript(thisAssembly, "SWP_API.SwaggerExtensions.CustomJavaScript.js");
                });
        }

        private static string GetXmlCommentsPath()
        {
            return $@"{AppDomain.CurrentDomain.BaseDirectory}\bin\SWP_API.XML";
        }
    }
}
