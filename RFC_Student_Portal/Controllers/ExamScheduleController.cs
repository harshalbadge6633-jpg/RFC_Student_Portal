using RFC_Student_Portal.Exceptions;
using RFC_Student_Portal.Services;
using RFC_Student_Portal.Services.Interface;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace RFC_Student_Portal.Controllers
{
    /// <summary>
    /// Displays student exam schedules by calling the ExamScheduleService API.
    /// </summary>
    [Authorize]
    public class ExamScheduleController : Controller
    {
        private readonly IExamScheduleApiClient _examScheduleApiClient;
        private readonly IUserContextService _userContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExamScheduleController"/> class.
        /// </summary>
        /// <param name="examScheduleApiClient">The API client used to call the exam schedule microservice.</param>
        /// <param name="userContext">The user context service.</param>
        public ExamScheduleController(IExamScheduleApiClient examScheduleApiClient, IUserContextService userContext)
        {
            _examScheduleApiClient = examScheduleApiClient;
            _userContext = userContext;
        }

        /// <summary>
        /// Displays the exam schedule search view.
        /// </summary>
        /// <returns>The index view.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Searches exam schedules without reloading the page.
        /// </summary>
        /// <param name="subjectSearch">The optional subject code or subject name search value.</param>
        /// <param name="upcomingOnly">A value indicating whether only upcoming exams should be returned.</param>
        /// <returns>A JSON response consumed by the view.</returns>
        [HttpGet]
        public async Task<JsonResult> Search(string subjectSearch,bool upcomingOnly = false)
        {
            try
            {
                var studentId =_userContext.GetStudentId();
                var acdSessId = _userContext.GetAcademicSessionId();
                var bearerToken = _userContext.GetBearerToken();
                var cancellationToken = Response.ClientDisconnectedToken;
                var schedules = upcomingOnly ? await _examScheduleApiClient.GetUpcomingScheduleAsync(studentId,acdSessId,bearerToken,cancellationToken)
                    : await _examScheduleApiClient
                        .GetSchedulesAsync(
                            studentId,
                            acdSessId,
                            subjectSearch,
                            bearerToken,
                            cancellationToken).ConfigureAwait(false); ;

                return Json(
                    new
                    {
                        success = true,
                        data = schedules.Select(
                            Helpers.ExamScheduleMapper.ToJsonRow)
                    },
                    JsonRequestBehavior.AllowGet);
            }
            catch (UnauthorizedAccessException ex)
            {
                Response.StatusCode = 403;

                return Json(
                    new
                    {
                        success = false,
                        message = ex.Message
                    },
                    JsonRequestBehavior.AllowGet);
            }
            catch (ApiClientException ex)
            {
                Response.StatusCode = 502;

                return Json(
                    new
                    {
                        success = false,
                        message = ex.Message
                    },
                    JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                Response.StatusCode = 502;

                return Json(
                    new
                    {
                        success = false,
                        message ="Unable to retrieve exam schedule right now."
                    },
                    JsonRequestBehavior.AllowGet);
            }
        }       

    }
}
