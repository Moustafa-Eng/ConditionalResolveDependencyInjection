using Microsoft.Extensions.DependencyInjection;

namespace ConditionalResolve
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var collection = new ServiceCollection();
            collection.AddScoped<EuropTaxCalculator>();
            collection.AddScoped<AustTaxCalculator>();

            collection.AddScoped<Func<UserLocations, ITaxCalculator>>(
                ServiceProvider =>
                {
                    var provider = ServiceProvider;
                    return location =>
                    {
                        switch (location)
                        {
                            case UserLocations.Europe:
                                return provider.GetService<EuropTaxCalculator>();
                            case UserLocations.Australia:
                                return provider.GetService<AustTaxCalculator>();
                            default:
                                throw new ArgumentException("Invalid location", nameof(location));
                        }
                    };
                });  
            
            collection.AddScoped<Purchase>();
            var serviceProvider = collection.BuildServiceProvider();
            var purchase = serviceProvider.GetService<Purchase>();
            var tax = purchase.Checkout(UserLocations.Australia);
            Console.WriteLine($"Tax: {tax}");
        }
    }
}
