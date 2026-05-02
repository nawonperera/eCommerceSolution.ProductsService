using eCommerce.BusinessLogicLayer.ServiceContracts;
using eCommerce.BusinessLogicLayer.Mappers;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using eCommerce.BusinessLogicLayer.Validators;

namespace eCommerce.ProductsService.BussinessLogicLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddBussinessLogicLayer(this IServiceCollection services)
    {
        //TO DO: Add Bussiness Logic Layer services into the IoC container.
        services.AddAutoMapper(typeof(ProductAddRequestToProductMappingProfile).Assembly);

        services.AddValidatorsFromAssemblyContaining<ProductAddRequestValidator>();

        services.AddScoped<IProductsService, eCommerce.BusinessLogicLayer.Services.ProductsService>();
        return services;
    }
}