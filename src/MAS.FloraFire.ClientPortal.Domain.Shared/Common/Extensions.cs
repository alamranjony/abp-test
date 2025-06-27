using System;
using System.ComponentModel;
using System.Reflection;

namespace MAS.FloraFire.ClientPortal.Common;

public static class Extensions
{
    /// <summary>
    /// Get the enum description
    /// </summary>
    /// <param name="enumValue"></param>
    /// <param name="isDescription"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public static string GetEnumDescription(this Enum enumValue, bool isDescription)
    {
        if (enumValue == null)
            throw new ArgumentNullException(nameof(enumValue));

        if (!isDescription)
            return enumValue.ToString();

        var field = enumValue.GetType().GetField(enumValue.ToString());
        var attribute = field?.GetCustomAttribute<DescriptionAttribute>();

        return attribute?.Description ?? enumValue.ToString();
    }
}
