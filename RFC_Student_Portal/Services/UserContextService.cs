using RFC_Student_Portal.Services.Interface;
using System;
using System.Configuration;
using System.Globalization;
using System.Security.Claims;
using System.Web;

namespace RFC_Student_Portal.Services
{
    public sealed class UserContextService : IUserContextService
    {
        private readonly HttpContextBase _httpContext;

        public UserContextService(HttpContextBase httpContext)
        {
            _httpContext = httpContext;
        }

        public int GetStudentId()
        {
            var claimsIdentity = _httpContext.User.Identity as ClaimsIdentity;

            var claimValue = claimsIdentity?.FindFirst("STUDENT_ID")?.Value;

            if (int.TryParse( claimValue,NumberStyles.Integer,CultureInfo.InvariantCulture, out var studentId))
            {
                return studentId;
            }

            if (_httpContext.Session["STUDENT_ID"] != null)
            {
                return Convert.ToInt32(_httpContext.Session["STUDENT_ID"],CultureInfo.InvariantCulture);
            }

            throw new UnauthorizedAccessException("Authenticated student context is missing.");
        }

        public int GetAcademicSessionId()
        {
            var claimsIdentity = _httpContext.User.Identity as ClaimsIdentity;

            var claimValue = claimsIdentity?.FindFirst("ACD_SESS_ID")?.Value;

            if (int.TryParse(claimValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var acdSessId))
            {
                return acdSessId;
            }

            if (_httpContext.Session["ACD_SESS_ID"] != null)
            {
                return Convert.ToInt32(_httpContext.Session["ACD_SESS_ID"],CultureInfo.InvariantCulture);
            }

            var configuredSessionId = ConfigurationManager.AppSettings["DefaultAcdSessId"];

            return int.TryParse(configuredSessionId,NumberStyles.Integer,CultureInfo.InvariantCulture, out acdSessId)? acdSessId : 1;
        }

        public string GetBearerToken()
        {
            var claimsIdentity = _httpContext.User.Identity as ClaimsIdentity;

            var token = claimsIdentity?.FindFirst("access_token")?.Value;

            if (!string.IsNullOrWhiteSpace(token))
            {
                return token;
            }

            return Convert.ToString(_httpContext.Session["ApiJwtToken"],CultureInfo.InvariantCulture) ?? string.Empty;
        }
    }
}