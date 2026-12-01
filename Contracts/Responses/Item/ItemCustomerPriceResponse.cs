namespace BillerContracts.Responses.Item;

public record ItemCustomerPriceResponse
{
    public int Version { get; set; }
    public decimal Price { get; set; }
}
