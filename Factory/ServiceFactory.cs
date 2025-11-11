using GestionStockv1.Model;
using GestionStockv1.Repository;
using GestionStockv1.Service;
using GestionStockv1.View;
using Microsoft.Extensions.DependencyInjection;

namespace GestionStockv1.Factory
{
    public static class ServiceFactory
    {
        public static ServiceProvider BuildServiceProvider()
        {
            var services = new ServiceCollection();


            services.AddSingleton<ICategorieRepository, InMemoryCategorieRepository>();
            services.AddSingleton<IProduitRepository, InMemoryProduitRepository>();

            services.AddTransient<ICategorieService, CategorieService>();
            services.AddTransient<IProduitService, ProduitService>();

            services.AddTransient<AppConsole>();

            return services.BuildServiceProvider();
        }
    }
}
