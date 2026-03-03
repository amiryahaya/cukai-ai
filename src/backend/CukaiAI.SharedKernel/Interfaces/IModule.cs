using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CukaiAI.SharedKernel.Interfaces;

public interface IModule
{
    static abstract IServiceCollection AddModule(IServiceCollection services, IConfiguration configuration);
    static abstract IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints);
}
