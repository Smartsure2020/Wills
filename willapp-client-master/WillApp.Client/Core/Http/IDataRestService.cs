using Refit;
using WillApp.Client.Core.Models;

namespace WillApp.Client.Core.Http;

public interface IDataRestService
{
    [Get("/Data/Countries")]
    Task<List<DropdownBase>> GetCountries(string? searchText);

    [Get("/Data/RelationTypes")]
    Task<List<DropdownBase>> GetRelationTypes();

    [Get("/Data/FlowTypes")]
    Task<List<DropdownBase>> GetFlowTypes();

    [Get("/Data/MaritalStatuses")]
    Task<List<DropdownBase>> GetMaritalStatuses();

    [Get("/Data/Wishes")]
    Task<List<DropdownBase>> GetWishes();
}