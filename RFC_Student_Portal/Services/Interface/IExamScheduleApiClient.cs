using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RFC_Student_Portal.ViewModels;

namespace RFC_Student_Portal.Services
{
    /// <summary>
    /// Defines API calls for student exam schedules.
    /// </summary>
    public interface IExamScheduleApiClient
    {
        /// <summary>
        /// Retrieves schedules from the API.
        /// </summary>
        /// <param name="studentId">The student identifier.</param>
        /// <param name="acdSessId">The academic session identifier.</param>
        /// <param name="subjectSearch">The optional subject search value.</param>
        /// <param name="bearerToken">The JWT bearer token.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>The matching schedules.</returns>
        Task<IReadOnlyCollection<ExamScheduleViewModel>> GetSchedulesAsync(
            int studentId,
            int acdSessId,
            string subjectSearch,
            string bearerToken,
            CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves upcoming schedules from the API.
        /// </summary>
        /// <param name="studentId">The student identifier.</param>
        /// <param name="acdSessId">The academic session identifier.</param>
        /// <param name="bearerToken">The JWT bearer token.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>The upcoming schedules.</returns>
        Task<IReadOnlyCollection<ExamScheduleViewModel>> GetUpcomingScheduleAsync(
            int studentId,
            int acdSessId,
            string bearerToken,
            CancellationToken cancellationToken);
    }
}
