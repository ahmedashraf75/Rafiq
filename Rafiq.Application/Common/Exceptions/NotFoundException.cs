namespace Rafiq.Application.Common.Exceptions
{
    /// <summary>
    /// Exception thrown when a requested resource is not found
    /// Use this for all HTTP 404 scenarios instead of InvalidOperationException
    /// </summary>
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message)
        {
        }

        public NotFoundException(string name, object key)
            : base($"{name} with key '{key}' was not found")
        {
        }
    }
}
