using System;

namespace RFC_Student_Portal.Exceptions
{
    public sealed class ApiClientException : Exception
    {
        public ApiClientException(string message) : base(message)
        {
        }
    }
}