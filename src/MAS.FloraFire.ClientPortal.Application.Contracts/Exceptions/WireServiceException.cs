using System;

namespace MAS.FloraFire.ClientPortal.Exceptions;

public class WireServiceException : Exception
{
    public WireServiceException() { }

    public WireServiceException(string message)
        : base(message) { }

    public WireServiceException(string message, Exception innerException)
        : base(message, innerException) { }
}
