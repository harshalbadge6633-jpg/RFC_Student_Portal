namespace RFC_Student_Portal.Models
{
    /// <summary>
    /// Represents the response envelope returned by the ExamScheduleService API.
    /// </summary>
    /// <typeparam name="T">The response payload type.</typeparam>
    public sealed class ApiResponse<T>
    {
        /// <summary>
        /// Gets or sets a value indicating whether the API operation succeeded.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Gets or sets the API response message.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the API response payload.
        /// </summary>
        public T Data { get; set; }
    }
}
