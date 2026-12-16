using BillerContracts.Clients.Clients;
using BillerContracts.Enums;
using BillerContracts.Requests.Item;
using BillerContracts.Responses.Item;
using AwesomeAssertions;
using static Clients.Tests.ClientTestHelper;

namespace Clients.Tests;

public class ItemClientTest
{
    private readonly FakeHttpMessageHandler _handler = new();
    private readonly ItemClient _client;

    public ItemClientTest()
    {
        _client = new ItemClient(Options(), _handler.CreateFactory());
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_GivenItemUrlMissing_Throws(string url)
    {
        //Act
        Action act = () => new ItemClient(Options(o => o.ItemUrl = url), _handler.CreateFactory());

        //Assert
        act.Should().Throw<ArgumentException>().WithMessage("URL is missing ItemUrl*");
    }

    [Fact]
    public async Task Get_GivenNoFilter_GetsResourceUrl()
    {
        //Act
        await _client.Get();

        //Assert
        _handler.ShouldHaveSent(HttpMethod.Get, ItemResource);
    }

    [Fact]
    public async Task Get_GivenRequest_SendsFieldsAsQuery()
    {
        //Act
        await _client.Get(new ItemGetRequest { SellerId = Id, CustomerId = Id });

        //Assert
        _handler.ShouldHaveSent(HttpMethod.Get, $"{ItemResource}?SellerId={Id}&CustomerId={Id}&Page=1&PageSize=p25");
    }

    [Fact]
    public async Task Get_GivenId_GetsIdUrl()
    {
        //Act
        await _client.Get(Id);

        //Assert
        _handler.ShouldHaveSent(HttpMethod.Get, $"{ItemResource}/{Id}");
    }

    [Fact]
    public async Task Get_GivenIdAndVersion_SendsVersionAsQuery()
    {
        //Act
        await _client.Get(Id, 2);

        //Assert
        _handler.ShouldHaveSent(HttpMethod.Get, $"{ItemResource}/{Id}?Version=2");
    }

    [Fact]
    public async Task GetVersions_GivenId_GetsVersionsUrl()
    {
        //Act
        await _client.GetVersions(Id);

        //Assert
        _handler.ShouldHaveSent(HttpMethod.Get, $"{ItemResource}/{Id}/versions");
    }

    // A customer id other than the item id, so a swapped pair sends a URL the tests reject
    private static readonly Guid CustomerId = Guid.Parse("99999999-8888-7777-6666-555555555555");

    [Fact]
    public async Task GetVersions_GivenIdAndCustomer_SendsCustomerAsQuery()
    {
        //Act
        await _client.GetVersions(Id, CustomerId);

        //Assert
        _handler.ShouldHaveSent(HttpMethod.Get, $"{ItemResource}/{Id}/versions?CustomerId={CustomerId}");
    }

    [Fact]
    public async Task SetCustomer_GivenIdsAndPrice_PutsToCustomerUrl()
    {
        //Act
        await _client.SetCustomer(Id, CustomerId, new ItemCustomerRequest { Price = 45m });

        //Assert
        _handler.ShouldHaveSent(HttpMethod.Put, $"{ItemResource}/{Id}/customers/{CustomerId}", "{\"Price\":45.0}");
    }

    [Fact]
    public async Task RemoveCustomer_GivenIds_DeletesCustomerUrl()
    {
        //Act
        await _client.RemoveCustomer(Id, CustomerId);

        //Assert
        _handler.ShouldHaveSent(HttpMethod.Delete, $"{ItemResource}/{Id}/customers/{CustomerId}");
    }

    [Fact]
    public async Task GetVersions_GivenResponse_ReturnsVersions()
    {
        //Arrange
        var expected = new ItemVersionListResponse
        {
            ItemId = Id,
            Versions = [new ItemVersionResponse { Version = 2, Name = "Iron throne", Price = 60m, ChangedDate = new DateTime(2026, 11, 10, 14, 30, 0, DateTimeKind.Utc) }]
        };
        _handler.ResponseBody = $"{{\"itemId\":\"{Id}\",\"versions\":[{{\"version\":2,\"name\":\"Iron throne\",\"price\":60,\"changedDate\":\"2026-11-10T14:30:00Z\"}}]}}";

        //Act
        ItemVersionListResponse itemVersionListResponse = await _client.GetVersions(Id);

        //Assert
        itemVersionListResponse.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task Get_GivenId_ReturnsItemWithVersion()
    {
        //Arrange
        var expected = new ItemResponse
        {
            Id = Id,
            SellerId = Id,
            Name = "Iron throne",
            Price = 60m,
            Quantity = 1m,
            Version = 2,
            CustomersOnly = true,
            Customers = [new ItemCustomerResponse { CustomerId = Id, Price = 45m, Prices = [new ItemCustomerPriceResponse { Version = 1, Price = 40m }, new ItemCustomerPriceResponse { Version = 2, Price = 45m }] }]
        };
        _handler.ResponseBody = $"{{\"id\":\"{Id}\",\"sellerId\":\"{Id}\",\"name\":\"Iron throne\",\"price\":60,\"quantity\":1,\"version\":2,\"customersOnly\":true,\"customers\":[{{\"customerId\":\"{Id}\",\"price\":45,\"prices\":[{{\"version\":1,\"price\":40}},{{\"version\":2,\"price\":45}}]}}]}}";

        //Act
        ItemResponse itemResponse = await _client.Get(Id);

        //Assert
        itemResponse.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task Add_GivenRequest_PostsJson()
    {
        //Act
        await _client.Add(new ItemAddRequest { Name = "n", SellerId = Id, CustomersOnly = true });

        //Assert
        _handler.ShouldHaveSent(HttpMethod.Post, ItemResource, $"{{\"Name\":\"n\",\"Price\":0.0,\"SellerId\":\"{Id}\",\"Quantity\":0.0,\"CustomersOnly\":true}}");
    }

    [Fact]
    public async Task Update_GivenRequest_PutsJson()
    {
        //Act
        await _client.Update(new ItemUpdateRequest());

        //Assert
        _handler.ShouldHaveSent(HttpMethod.Put, ItemResource, "{}");
    }

    [Fact]
    public async Task Delete_GivenId_DeletesIdUrl()
    {
        //Act
        await _client.Delete(Id);

        //Assert
        _handler.ShouldHaveSent(HttpMethod.Delete, $"{ItemResource}/{Id}");
    }
}
