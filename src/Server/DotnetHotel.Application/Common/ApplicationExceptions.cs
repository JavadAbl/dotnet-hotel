namespace DotnetHotel.Application.Common;

public sealed class ResourceNotFoundException(string resource, object key)
    : Exception($"{resource} '{key}' was not found.");
