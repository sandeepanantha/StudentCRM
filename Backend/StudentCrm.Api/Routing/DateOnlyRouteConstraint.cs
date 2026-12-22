using Microsoft.AspNetCore.Routing;

namespace StudentCrm.Api.Routing;

/// <summary>
/// Route constraint that matches only when the value parses as a DateOnly (e.g. 2025-08-15).
/// Registered under the name "DateOnly" for use in route templates like {date:DateOnly}.
/// </summary>
public class DateOnlyRouteConstraint : IRouteConstraint
{
    public bool Match(
        HttpContext? httpContext,
        IRouter? route,
        string routeKey,
        RouteValueDictionary values,
        RouteDirection routeDirection)
    {
        return values.TryGetValue(routeKey, out var value)
            && value is not null
            && DateOnly.TryParse(value.ToString(), out _);
    }
}