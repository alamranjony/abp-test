using System;

namespace MAS.FloraFire.ClientPortal.Exceptions;

public class MasDirectException : WireServiceException
{
    public MasDirectException() { }

    public MasDirectException(string message)
        : base(message) { }

    public MasDirectException(string message, Exception innerException)
        : base(message, innerException) { }
}
