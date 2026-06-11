using Newtonsoft.Json;
using RFC_Student_Portal.Constants;
using RFC_Student_Portal.Exceptions;
using RFC_Student_Portal.Models;
using RFC_Student_Portal.ViewModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace RFC_Student_Portal.Services
{
    /// <summary>
    /// Calls the ExamScheduleService API through HttpClient.
    /// </summary>
    public sealed class ExamScheduleApiClient : IExamScheduleApiClient
    {
        private readonly HttpClient _httpClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExamScheduleApiClient"/> class.
        /// </summary>
        /// <param name="httpClient">The injected HTTP client.</param>
        public ExamScheduleApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <inheritdoc />
        public Task<IReadOnlyCollection<ExamScheduleViewModel>> GetSchedulesAsync(int studentId,int acdSessId,string subjectSearch,string bearerToken,CancellationToken cancellationToken)
        {
            var uri = BuildScheduleUri(ApiRoutes.ExamSchedule, studentId, acdSessId, subjectSearch);
            return SendAsync(uri, bearerToken, cancellationToken);
        }

        /// <inheritdoc />
        public Task<IReadOnlyCollection<ExamScheduleViewModel>> GetUpcomingScheduleAsync(int studentId,int acdSessId,string bearerToken,CancellationToken cancellationToken)
        {
            var uri = BuildScheduleUri(ApiRoutes.UpcomingExamSchedule, studentId, acdSessId, null);
            return SendAsync(uri, bearerToken, cancellationToken);
        }

        private async Task<IReadOnlyCollection<ExamScheduleViewModel>>SendAsync(Uri uri, string bearerToken,CancellationToken cancellationToken)
        {
             var request = new HttpRequestMessage( HttpMethod.Get, uri);

            if (!string.IsNullOrWhiteSpace(bearerToken))
            {
                request.Headers.Authorization =  new AuthenticationHeaderValue("Bearer", bearerToken);
            }

             var response =  await _httpClient.SendAsync(request,cancellationToken).ConfigureAwait(false);

            var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                throw new ApiClientException( $"Exam Schedule API request failed. Status Code: {(int)response.StatusCode}");
            }

            var apiResponse = JsonConvert.DeserializeObject<ApiResponse<IReadOnlyCollection<ExamScheduleViewModel>>>(content);

            if (apiResponse == null)
            {
                throw new ApiClientException( "Unable to deserialize API response.");
            }

            if (!apiResponse.Success)
            {
                throw new ApiClientException(apiResponse.Message ??"API returned unsuccessful response.");
            }

            return apiResponse.Data ?? Array.Empty<ExamScheduleViewModel>();
        }

        private Uri BuildScheduleUri(string relativePath, int studentId, int acdSessId, string subjectSearch)
        {
            if (_httpClient.BaseAddress == null)
            {
                throw new InvalidOperationException("HttpClient BaseAddress is not configured.");
            }

            var query = HttpUtility.ParseQueryString(string.Empty);
            query["studentId"] = studentId.ToString(CultureInfo.InvariantCulture);
            query["acdSessId"] = acdSessId.ToString(CultureInfo.InvariantCulture);

            if (!string.IsNullOrWhiteSpace(subjectSearch))
            {
                query["subjectSearch"] = subjectSearch.Trim();
            }

            var builder = new UriBuilder(new Uri(_httpClient.BaseAddress, relativePath))
            {
                Query = query.ToString()
            };

            return builder.Uri;
        }
    }
}
