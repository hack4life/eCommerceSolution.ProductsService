using BusinessLogicLayer.Mappers;
using BusinessLogicLayer.ServiceContracts;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SharpGrip.FluentValidation.AutoValidation.Endpoints.Extensions;

namespace BusinessLogicLayer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBLLServices(this IServiceCollection services)
        {

            services.AddAutoMapper(cfg => { }, typeof(ProductAddRequestToProductMappingProfile));
            services.AddValidatorsFromAssemblyContaining<AddProductRequestValidator>();
            services.AddFluentValidationAutoValidation();

            services.AddTransient<IProductService, ProductService>();
            return services;
        }
    }
}
