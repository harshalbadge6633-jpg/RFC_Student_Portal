using System.Web.Mvc;

namespace RFC_Student_Portal.App_Start
{
    /// <summary>
    /// Registers global MVC filters.
    /// </summary>
    public static class FilterConfig
    {
        /// <summary>
        /// Registers global filters.
        /// </summary>
        /// <param name="filters">The global filter collection.</param>
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
