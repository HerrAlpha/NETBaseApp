
namespace mindra.Controllers.Library.Exceptions
{
    public class AuthenticationException : Exception
    {
        public int StatusCode { get; }

        public AuthenticationException(string message, int statusCode = 401)
            : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
