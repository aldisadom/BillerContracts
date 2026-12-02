namespace BillerContracts.Requests.Item;

public record ItemGetRequest : PagedRequest
{
    public Guid? SellerId { get; set; }
    public Guid? CustomerId { get; set; }
}
