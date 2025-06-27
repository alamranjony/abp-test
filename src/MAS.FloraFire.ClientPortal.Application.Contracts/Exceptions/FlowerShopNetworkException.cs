using System;

namespace MAS.FloraFire.ClientPortal.Exceptions;

public class FlowerShopNetWorkException : WireServiceException
{
    public FlowerShopNetWorkException() { }

    public FlowerShopNetWorkException(string message)
        : base(message) { }

    public FlowerShopNetWorkException(string message, Exception innerException)
        : base(message, innerException) { }
}
