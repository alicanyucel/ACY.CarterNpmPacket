using Microsoft.AspNetCore.Routing;

namespace ACY.CarterLibrary;

public interface ICarterModule
{
    void AddRoutes(IEndpointRouteBuilder app);
}
