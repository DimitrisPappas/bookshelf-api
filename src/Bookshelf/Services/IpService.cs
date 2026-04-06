namespace Bookshelf.Services;

public interface IIpService
{
    /// <summary>
    /// Gets the IP address of the request.
    /// </summary>
    /// <returns>The IP address as a string.</returns>
    string? GetIp();
}

public class IpService : IIpService
{
    /// <inheritdoc/>
    public string? GetIp()
    {
        // TODO Get real client ip address
        // var ip = context.Connection.RemoteIpAddress?.MapToIPv4();
        
        const string ipGreece = "37.98.194.42";
        const string ipCanada = "103.140.3.0";
        const string ipItaly = "62.101.64.5";
        return ipGreece;
    }
}