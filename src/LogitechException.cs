using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Kwerty.DviZe.Logitech;

/// <summary>
/// Thrown when a device operation fails.
/// </summary>
public class LogitechException(string message = "Could not complete operation.", Exception innerException = null)
    : Exception(message, innerException)
{
    [StackTraceHidden]
    internal static void ThrowIf([DoesNotReturnIf(true)] bool condition)
    {
        if (condition)
        {
            throw new LogitechException();
        }
    }
}
