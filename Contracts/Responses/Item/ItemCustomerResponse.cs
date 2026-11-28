namespace BillerContracts.Responses.Item;

public record ItemCustomerResponse
{
    public Guid CustomerId { get; set; }
    public decimal? Price { get; set; }
}
