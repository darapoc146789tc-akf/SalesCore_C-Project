namespace SalesManager.Controller
{
    /// <summary>
    /// Raised when the supplied username does not exist or the password does not match.
    /// The caller should show a single, non-specific message so valid usernames cannot be probed.
    /// </summary>
    public sealed class InvalidCredentialsException : Exception
    {
        public InvalidCredentialsException() : base("Invalid credentials")
        {
        }

        public InvalidCredentialsException(string message) : base(message)
        {
        }
    }

    /// <summary>
    /// Raised when the username or password is missing from the login request.
    /// </summary>
    public sealed class MissingCredentialsException : Exception
    {
        public MissingCredentialsException(string message) : base(message)
        {
        }
    }
}
