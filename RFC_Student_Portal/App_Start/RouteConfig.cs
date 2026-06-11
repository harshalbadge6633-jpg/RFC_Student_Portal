using System.Web.Mvc;
using System.Web.Routing;

namespace RFC_Student_Portal.App_Start
{
    /// <summary>
    /// Registers MVC routes.
    /// </summary>
    public static class RouteConfig
    {
        /// <summary>
        /// Registers route definitions.
        /// </summary>
        /// <param name="routes">The route collection.</param>
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "ExamSchedule", action = "Index", id = UrlParameter.Optional });
        }
    }
}
