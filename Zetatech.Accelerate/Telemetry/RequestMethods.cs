namespace Zetatech.Accelerate.Telemetry;

/// <summary>
/// The methods of a request.
/// </summary>
public enum RequestMethods
{
    /// <summary>
    /// The GET method.
    /// </summary>
    Get = 1,
    /// <summary>
    /// The HEAD method.
    /// </summary>
    Head = 2,
    /// <summary>
    /// The POST method.
    /// </summary>
    Post = 3,
    /// <summary>
    /// The PUT method.
    /// </summary>
    Put = 4,
    /// <summary>
    /// The DELETE method.
    /// </summary>
    Delete = 5,
    /// <summary>
    /// The CONNECT method.
    /// </summary>
    Connect = 6,
    /// <summary>
    /// The OPTIONS method.
    /// </summary>
    Options = 7,
    /// <summary>
    /// The TRACE method.
    /// </summary>
    Trace = 8,
    /// <summary>
    /// The PATCH method.
    /// </summary>
    Patch = 9,
    /// <summary>
    /// Any other method.
    /// </summary>
    Other = 10
}
