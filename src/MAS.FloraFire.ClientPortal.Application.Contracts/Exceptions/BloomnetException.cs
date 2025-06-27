using System;

namespace MAS.FloraFire.ClientPortal.Exceptions;

public class BloomnetException : WireServiceException
{
    public BloomnetException() { }

    public BloomnetException(string message)
        : base(message) { }

    public BloomnetException(string message, Exception innerException)
        : base(message, innerException) { }
}
