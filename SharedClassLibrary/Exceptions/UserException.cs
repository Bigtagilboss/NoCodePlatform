
public class UserNotFoundException : Exception
{
    public UserNotFoundException(string message) : base(message)
    {
    }
}
public class UserNonAuthorizeException : Exception
{
    public UserNonAuthorizeException(string message) : base(message)
    {
    }
}
public class UserPermissionException : Exception
{
    public UserPermissionException(string message) : base(message)
    {
    }
}
public class UserEmptyDataException : Exception
{
    public UserEmptyDataException(string message) : base(message)
    {
    }
    }