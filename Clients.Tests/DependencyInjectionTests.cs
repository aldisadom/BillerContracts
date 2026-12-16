using BillerContracts.Clients;
using BillerContracts.Clients.Clients;
using BillerContracts.Clients.Interfaces;
using AwesomeAssertions;
using AwesomeAssertions.Execution;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Clients.Tests;

public class DependencyInjectionTests
{
    private static readonly Dictionary<Type, Type> _expectedClients = new()
    {
        [typeof(IUserClient)] = typeof(UserClient),
        [typeof(ICustomerClient)] = typeof(CustomerClient),
        [typeof(ISellerClient)] = typeof(SellerClient),
        [typeof(IItemClient)] = typeof(ItemClient),
        [typeof(IInvoiceClient)] = typeof(InvoiceClient),
        [typeof(ISeriesClient)] = typeof(SeriesClient),
    };

    [Fact]
    public void AddBillerClients_GivenConfiguration_RegistersAllClientsAndBindsOptions()
    {
        // Arrange
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["UserUrl"] = "https://api.test/users",
                ["CustomerUrl"] = "https://api.test/customers",
                ["SellerUrl"] = "https://api.test/sellers",
                ["ItemUrl"] = "https://api.test/items",
                ["InvoiceUrl"] = "https://api.test/invoices",
                ["SeriesUrl"] = "https://api.test/series",
            })
            .Build();
        var services = new ServiceCollection();

        // Act
        var returnedServices = services.AddBillerClients(configuration);
        using var serviceProvider = services.BuildServiceProvider();
        using var scope = serviceProvider.CreateScope();

        // Assert
        using var _ = new AssertionScope();

        returnedServices.Should().BeSameAs(services);
        scope.ServiceProvider.GetRequiredService<IOptions<ClientsOptions>>().Value.Should().BeEquivalentTo(new ClientsOptions
        {
            UserUrl = "https://api.test/users",
            CustomerUrl = "https://api.test/customers",
            SellerUrl = "https://api.test/sellers",
            ItemUrl = "https://api.test/items",
            InvoiceUrl = "https://api.test/invoices",
            SeriesUrl = "https://api.test/series",
        });
        scope.ServiceProvider.GetService<IHttpClientFactory>().Should().NotBeNull();

        foreach (var (serviceType, implementationType) in _expectedClients)
        {
            services.Should().ContainSingle(d => d.ServiceType == serviceType)
                .Which.Lifetime.Should().Be(ServiceLifetime.Scoped, "{0} should be scoped", serviceType.Name);

            scope.ServiceProvider.GetService(serviceType)
                .Should().BeOfType(implementationType, "{0} should resolve to {1}", serviceType.Name, implementationType.Name);
        }
    }
}
