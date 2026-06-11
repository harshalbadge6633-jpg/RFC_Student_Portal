using System.Web.Mvc;
using System.Web.Routing;
using RFC_Student_Portal.App_Start;

namespace RFC_Student_Portal
{
    /// <summary>
    /// ASP.NET MVC application entry point.
    /// </summary>
    public class MvcApplication : System.Web.HttpApplication
    {
        /// <summary>
        /// Handles application startup.
        /// </summary>
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            DependencyConfig.RegisterDependencies();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }
    }
}
