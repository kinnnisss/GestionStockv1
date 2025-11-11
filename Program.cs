using GestionStockv1.Factory;
using GestionStockv1.View;
using Microsoft.Extensions.DependencyInjection;

namespace GestionStockv1
{
    internal class Program
    {
        private Program() { }
        static void Main(string[] args)
        {
            ServiceProvider provider = ServiceFactory.BuildServiceProvider();

            var app = provider.GetRequiredService<AppConsole>();


            app.Run();
        }
    }
}
