namespace BillerContracts.Requests.Item;

public record ItemAddRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public Guid SellerId { get; set; }
    public decimal Quantity { get; set; }
    public bool CustomersOnly { get; set; }
}
