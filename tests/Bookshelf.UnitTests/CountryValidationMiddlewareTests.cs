using Bookshelf.HttpClients;
using Bookshelf.Middlewares;
using Bookshelf.Services;
using Bookshelf.Validations;
using Microsoft.AspNetCore.Http;
using Moq;

namespace Bookshelf.UnitTests;

[TestFixture]
public class CountryValidationMiddlewareTests
{
    private Mock<IIpService> _ipServiceMock;
    private Mock<ICacheService> _cacheServiceMock;
    private Mock<IIpapiHttpClient> _ipapiHttpClientMock;
    private bool _nextCalled;
    private RequestDelegate _next;
    private CountryValidationMiddleware _sut;

    [SetUp]
    public void SetUp()
    {
        _ipServiceMock = new Mock<IIpService>();
        _cacheServiceMock = new Mock<ICacheService>();
        _ipapiHttpClientMock = new Mock<IIpapiHttpClient>();
        
        _next = ctx =>
        {
            _nextCalled = true;
            return Task.CompletedTask;
        };
        
        _sut = new CountryValidationMiddleware(_next, _ipServiceMock.Object, _cacheServiceMock.Object);
    }

    [Test]
    public async Task InvokeAsync_CachedCountry_AllowsRequest()
    {
        // Arrange
        var ip = "1.2.3.4";
        var countryCode = "GR";
        
        var attribute = new RequireCountryAttribute(countryCode);
        var endpoint = new Endpoint(ctx => 
            Task.CompletedTask, 
            new EndpointMetadataCollection(attribute), 
            "test");
        var context = new DefaultHttpContext();
        context.SetEndpoint(endpoint);

        _ipServiceMock
            .Setup(s => s.GetIp())
            .Returns(ip);
        
        _cacheServiceMock
            .Setup(c => c.GetRedisStringAsync(ip))
            .ReturnsAsync(countryCode);

        // Act
        await _sut.InvokeAsync(context, _ipapiHttpClientMock.Object);

        // Assert
        Assert.That(_nextCalled, Is.True, "Middleware should allow request to continue.");
        
        // Verify 
        _ipServiceMock.Verify(i => i.GetIp(), Times.Once);
        _cacheServiceMock.Verify(c => c.GetRedisStringAsync(ip), Times.Once);
        _ipapiHttpClientMock.Verify(i => i.GetCountryFromIpAsync(It.IsAny<string>()), Times.Never);
    }
    
    [TestCase("GR")]
    [TestCase("gr")]
    public async Task InvokeAsync_CacheMiss_CallsIpapiAndCaches_AllowsRequest(string countryCode)
    {
        // Arrange
        var ip = "1.2.3.4";
        
        var attribute = new RequireCountryAttribute(countryCode);
        var endpoint = new Endpoint(ctx => 
            Task.CompletedTask, 
            new EndpointMetadataCollection(attribute),
            "test");
        var context = new DefaultHttpContext();
        context.SetEndpoint(endpoint);
        
        _ipServiceMock
            .Setup(i => i.GetIp())
            .Returns(ip);
        
        _cacheServiceMock
            .Setup(c => c.GetRedisStringAsync(ip))
            .ReturnsAsync(string.Empty);
        
        _ipapiHttpClientMock
            .Setup(i => i.GetCountryFromIpAsync(ip))
            .ReturnsAsync("GR");

        _cacheServiceMock
            .Setup(c => c.SetRedisStringAsync(ip, countryCode.ToUpper(), It.IsAny<long>()));
        
        // Act
        await _sut.InvokeAsync(context, _ipapiHttpClientMock.Object);

        // Assert
        Assert.That(_nextCalled, Is.True, "Middleware should allow request to continue.");
        
        // Verify 
        _ipServiceMock.Verify(i => i.GetIp(), Times.Once);
        _cacheServiceMock.Verify(c => c.GetRedisStringAsync(ip), Times.Once);
        _ipapiHttpClientMock.Verify(i => i.GetCountryFromIpAsync(ip), Times.Once);
        _cacheServiceMock.Verify(c => c.SetRedisStringAsync(ip, "GR", It.IsAny<long>()), Times.Once);
    }

    [Test]
    public async Task InvokeAsync_CacheMiss_CallIpapi_InvalidCountryCode_Returns403AndDoesNotCallNext_DeniesRequest()
    {
        // Arrange
        var ip = "1.2.3.4";
        var countryCode = "CA";
        var allowedCountryCode = "GR";

        var attribute = new RequireCountryAttribute(allowedCountryCode);
        var endpoint = new Endpoint(ctx => 
                Task.CompletedTask, 
            new EndpointMetadataCollection(attribute),
            "test");
        var context = new DefaultHttpContext();
        context.SetEndpoint(endpoint);

        _ipServiceMock
            .Setup(i => i.GetIp())
            .Returns(ip);
        
        _cacheServiceMock
            .Setup(c => c.GetRedisStringAsync(ip))
            .ReturnsAsync(string.Empty);
        
        _ipapiHttpClientMock
            .Setup(i => i.GetCountryFromIpAsync(ip))
            .ReturnsAsync(countryCode);
        
        _cacheServiceMock
            .Setup(c => c.SetRedisStringAsync(ip, countryCode.ToUpper(), It.IsAny<long>()));

        var nextCalled = false;
        RequestDelegate next = ctx =>
        {
            nextCalled = false;
            return Task.CompletedTask;
        };
        
        var sut = new CountryValidationMiddleware(next, _ipServiceMock.Object, _cacheServiceMock.Object);
        
        // Act 
        await sut.InvokeAsync(context, _ipapiHttpClientMock.Object);
        
        // Assert
        Assert.That(nextCalled, Is.False, "Middleware allow request to continue with 403 status response.");
        Assert.That(context.Response.StatusCode, Is.EqualTo(StatusCodes.Status403Forbidden));
        
        // Verify 
        _ipServiceMock.Verify(i => i.GetIp(), Times.Once);
        _cacheServiceMock.Verify(c => c.GetRedisStringAsync(ip), Times.Once);
        _ipapiHttpClientMock.Verify(i => i.GetCountryFromIpAsync(ip), Times.Once);
        _cacheServiceMock.Verify(c => c.SetRedisStringAsync(ip, countryCode, It.IsAny<long>()), Times.Once);
    }
    
    [Test]
    public async Task InvokeAsync_CacheMiss_CallIpapi_EmptyString_Returns403AndDoesNotCallNext_DeniesRequest()
    {
        // Arrange
        var ip = "1.2.3.4";
        var countryCode = string.Empty;
        var allowedCountryCode = "GR";

        var attribute = new RequireCountryAttribute(allowedCountryCode);
        var endpoint = new Endpoint(ctx => 
                Task.CompletedTask, 
            new EndpointMetadataCollection(attribute),
            "test");
        var context = new DefaultHttpContext();
        context.SetEndpoint(endpoint);

        _ipServiceMock
            .Setup(i => i.GetIp())
            .Returns(ip);
        
        _cacheServiceMock
            .Setup(c => c.GetRedisStringAsync(ip))
            .ReturnsAsync(string.Empty);
        
        _ipapiHttpClientMock
            .Setup(i => i.GetCountryFromIpAsync(ip))
            .ReturnsAsync(countryCode);

        var nextCalled = false;
        RequestDelegate next = ctx =>
        {
            nextCalled = false;
            return Task.CompletedTask;
        };
        
        var sut = new CountryValidationMiddleware(next, _ipServiceMock.Object, _cacheServiceMock.Object);
        
        // Act 
        await sut.InvokeAsync(context, _ipapiHttpClientMock.Object);
        
        // Assert
        Assert.That(nextCalled, Is.False, "Middleware allow request to continue with 403 status response.");
        Assert.That(context.Response.StatusCode, Is.EqualTo(StatusCodes.Status403Forbidden));
        
        // Verify 
        _ipServiceMock.Verify(i => i.GetIp(), Times.Once);
        _cacheServiceMock.Verify(c => c.GetRedisStringAsync(ip), Times.Once);
        _ipapiHttpClientMock.Verify(i => i.GetCountryFromIpAsync(ip), Times.Once);
        _cacheServiceMock.Verify(c => c.SetRedisStringAsync(ip, countryCode, It.IsAny<long>()), Times.Never);
    }
}