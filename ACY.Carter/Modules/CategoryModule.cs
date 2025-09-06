using ACY.CarterLibrary;

namespace ACY.Carter.Modules
{
    public class CategoryModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder builder)
        {
            var app = builder.MapGroup("/categories");
            app.MapGet(string.Empty, () =>
            {
                return "hello from categories";
            });
        }
    }
}
