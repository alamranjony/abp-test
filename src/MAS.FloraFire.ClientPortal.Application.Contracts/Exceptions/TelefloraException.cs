using System;

namespace MAS.FloraFire.ClientPortal.Exceptions;

public class TelefloraException : WireServiceException
{
    public TelefloraException() { }

    public TelefloraException(string message)
        : base(message) { }

    public TelefloraException(string message, Exception innerException)
        : base(message, innerException) { }
}
