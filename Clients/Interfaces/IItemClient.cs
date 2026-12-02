using BillerContracts.Requests.Item;
using BillerContracts.Responses;
using BillerContracts.Responses.Item;

namespace BillerContracts.Clients.Interfaces;

public interface IItemClient
{
    Task<AddResponse> Add(ItemAddRequest item);
    Task Delete(Guid id);
    Task<ItemListResponse> Get();
    Task<ItemListResponse> Get(ItemGetRequest request);
    Task<ItemResponse> Get(Guid id);
    Task<ItemResponse> Get(Guid id, int version);
    Task<ItemVersionListResponse> GetVersions(Guid id);
    Task<ItemVersionListResponse> GetVersions(Guid id, Guid customerId);
    Task RemoveCustomer(Guid id, Guid customerId);
    Task SetCustomer(Guid id, Guid customerId, ItemCustomerRequest request);
    Task Update(ItemUpdateRequest item);
}
