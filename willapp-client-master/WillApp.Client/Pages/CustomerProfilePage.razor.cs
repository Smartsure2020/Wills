using Blazored.Toast.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using WillApp.Client.Core.Http;
using WillApp.Client.Core.Http.Contracts;
using WillApp.Client.Core.Http.Contracts.Requests;
using WillApp.Client.Core.Http.Contracts.Responses;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Primitives;
using WillApp.Client.Core.Services;

namespace WillApp.Client.Pages;

public sealed partial class CustomerProfilePage
{
    [Inject] private IComponentService _componentService { get; set; }
    [Inject] private ICustomerRestService _customerRestService { get; set; }
    [Inject] private IFlowRestService _flowRestService { get; set; }
    [Inject] private IDocumentRestService _documentRestService { get; set; }
    [Inject] private IAccountRestService _accountRestService { get; set; }
    [Inject] private IEstateMatterRestService _estateMatterRestService { get; set; }
    [Inject] private INavigatorService _navigator { get; set; }
    [Inject] private IToastService _toastService { get; set; }
    [Inject] private IJSRuntime _jsRuntime { get; set; }

    [Parameter] public int CustomerId { get; init; }

    CustomerDto Customer { get; set; } = new();
    FlowDto Flow { get; set; } = new();
    FlowDto ExecutorFlow { get; set; } = new();
    ParentDocumentDto ParentDocument { get; set; } = new();
    List<PreviousParentDto> PreviousParents { get; set; } = new();
    PagedList<AccountDto> Accounts { get; set; } = new();
    CreateFlowRequest ExecutorRequest { get; set; } = new() { FlowTypeId = 3 };

    List<EstateMatterListItem> EstateMatters { get; set; } = [];

    bool _addModalState, _assignModalState, _newVersionModal, _versionHistoryModalState, _showCalculation;
    bool _isCreatingMatter;
    bool _duplicateMatterWarning;
    string? _createMatterError;

    DocumentAddRequest AddRequest { get; set; } = new();
    DocumentUpdateRequest UpdateRequest { get; set; } = new();
    AssignRequest AssignRequest { get; set; } = new();

    private CalculationItemResponse CalculationItem { get; set; } = new();

    IBrowserFile _file;
    private bool _moveState;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            LoadingHandler.StartLoading();

            Customer = await _customerRestService.GetCustomer(CustomerId);
            Accounts = await _accountRestService.GetByTypeId(new BrokerRequest()
            {
                AccountTypeId = 2
            });
            await HandleUpdateFlowAsync();
            ExecutorFlow = await GetFlowAsync(3);
            await FetchDocumentAsync(0);
            await LoadEstateMattersAsync();
        }
        catch (Exception ex)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task LoadEstateMattersAsync()
    {
        try
        {
            var allMatters = await _estateMatterRestService.List();
            EstateMatters = allMatters.Where(m => m.CustomerId == CustomerId).ToList();
        }
        catch
        {
            // Non-fatal: the profile page still functions without the Estate Matter summary.
        }
    }

    private async Task CreateEstateMatter(bool confirmDuplicate = false)
    {
        if (_isCreatingMatter)
        {
            return;
        }

        _isCreatingMatter = true;
        _createMatterError = null;
        _duplicateMatterWarning = false;
        LoadingHandler.StartLoading();

        try
        {
            var response = await _estateMatterRestService.Create(new EstateMatterCreateRequest
            {
                CustomerId = CustomerId,
                ConfirmDuplicate = confirmDuplicate
            });

            if (response.IsSuccessStatusCode)
            {
                _navigator.GoToEstateMatterDetail(response.Content);
                return;
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                _duplicateMatterWarning = true;
            }
            else
            {
                _createMatterError = "Unable to create the Estate Matter. Please try again.";
                _toastService.ShowToast(ToastLevel.Error, "Unable to create the Estate Matter");
            }
        }
        catch
        {
            _createMatterError = "Unable to reach the API to create this Estate Matter.";
            _toastService.ShowToast(ToastLevel.Error, "Unable to reach the API to create this Estate Matter");
        }
        finally
        {
            _isCreatingMatter = false;
            LoadingHandler.StopLoading();
        }
    }

    private async Task HandleUpdateFlowAsync()
    {
        var newFlow = await GetFlowAsync(1);
        var updateFlow = await GetFlowAsync(2);
        Flow = updateFlow.Id == 0 ? newFlow : updateFlow;
    }

    private async Task<FlowDto> GetFlowAsync(int flowTypeId)
    {
        return await _flowRestService.GetByCustomer(new GetCustomerRequest()
        {
            CustomerId = CustomerId,
            FlowTypeId = flowTypeId
        });
    }

    private async Task OnAccountSelected(string id)
    {
        AssignRequest.UserId = id;
        AssignRequest.CustomerId = CustomerId;
    }

    private List<long> selectedDocuments = [];
    private void SetSelected(DocumentItemDto documentDto)
    {
        if (documentDto.Selected)
        {
            selectedDocuments.Remove(documentDto.Id);
        }
        else
        {
            selectedDocuments.Add(documentDto.Id);
        }

        documentDto.Selected = !documentDto.Selected;
    }

    private async Task CancelMove()
    {
        if (selectedDocuments.Count != 0)
        {
            selectedDocuments.Clear();
            await FetchDocumentAsync(ParentDocument.ParentId);
        }

        _moveState = false;
    }

    private async Task MoveDocumentsAsync()
    {
        try
        {
            LoadingHandler.StartLoading();

            MoveDocumentRequest request = new()
            {
                ParentId = ParentDocument.ParentId,
                Documents = selectedDocuments
            };

            var response = await _documentRestService.Move(request);

            if (!response.IsSuccessStatusCode)
            {
                return;
            }

            _moveState = false;
            selectedDocuments.Clear();
            await FetchDocumentAsync(ParentDocument.ParentId);
        }
        catch (Exception e)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task ReassignBroker()
    {
        try
        {
            LoadingHandler.StartLoading();

            var response = await _customerRestService.AssignBroker(AssignRequest);

            if (!response.IsSuccessStatusCode)
            {
                _toastService.ShowToast(ToastLevel.Error, "Could not reassign customer's responsible broker");
                return;
            }

            _toastService.ShowToast(ToastLevel.Success, "Successfully reassigned");
            await RefreshAsync();
        }
        catch (Exception e)
        {
        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task RefreshAsync()
    {
        Customer = await _customerRestService.GetCustomer(CustomerId);
        await HandleUpdateFlowAsync();
        ExecutorFlow = await GetFlowAsync(3);
        await FetchDocumentAsync(0);
    }

    private async Task OnDocumentClick(long documentId, long parentId)
    {
        ParentDocument = await _customerRestService.GetDocuments(new CustomerDocumentRequest()
        {
            CustomerId = CustomerId,
            ParentId = documentId
        });

        if (ParentDocument.ParentId != 0 && !PreviousParents.Select(c => c.ParentId).Contains(parentId))
        {
            PreviousParents.Add(new PreviousParentDto()
            {
                ParentId = parentId,
                Parent = ParentDocument.Parent
            });
        }
    }

    private async Task FetchDocumentAsync(long documentId)
    {
        ParentDocument = await _customerRestService.GetDocuments(new CustomerDocumentRequest()
        {
            CustomerId = CustomerId,
            ParentId = documentId
        });

        foreach (var item in ParentDocument.Documents)
        {
            if (selectedDocuments.Contains(item.Id))
            {
                item.Selected = true;
            }
        }
    }

    private async Task RemoveDocument(long documentId, long parentId)
    {
        try
        {
            LoadingHandler.StartLoading();

            var response = await _documentRestService.Delete(documentId);

            if (!response.IsSuccessStatusCode)
            {
                return;
            }

            await FetchDocumentAsync(parentId);
        }
        catch (Exception e)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task OnFlowUpdated(int flowTypeId)
    {
        try
        {
            LoadingHandler.StartLoading();

            Flow = await _flowRestService.GetByCustomer(new GetCustomerRequest()
            {
                CustomerId = CustomerId,
                FlowTypeId = flowTypeId
            });
        }
        catch (Exception e)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task ClearPreviousDocs() 
    {
        PreviousParents.Clear();
        await FetchDocumentAsync(0);
    }

    private async Task SingleUpload(InputFileChangeEventArgs e)
    {
        try
        {
            _file = e.File;
            using MemoryStream ms = new();
            await _file.OpenReadStream(int.MaxValue).CopyToAsync(ms);
            AddRequest.FileInfo.FileBytes = ms.ToArray();
            AddRequest.FileInfo.FileName = _file.Name;
            AddRequest.FileInfo.ContentType = _file.ContentType;
        }
        catch (Exception ex)
        {

        }
    }

    private async Task AddDocument()
    {
        LoadingHandler.StartLoading();

        try
        {
            AddRequest.CustomerId = CustomerId;
            AddRequest.ParentId = ParentDocument.ParentId;

            var response = await _documentRestService.UploadDocument(AddRequest);

            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                return;
            }

            _componentService.SwitchState(ref _addModalState);

            await FetchDocumentAsync(ParentDocument.ParentId);
        }
        catch (Exception)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task RequestUpdate()
    {
        try
        {
            LoadingHandler.StartLoading();
            var response = await _flowRestService.Create(new CreateFlowRequest()
            {
                CustomerId = CustomerId,
                FlowTypeId = 2
            });

            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                return;
            }

            Flow = await GetFlowAsync(2);
        }
        catch (Exception)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task OnExecutorFlowClick()
    {
        try
        {
            Accounts = await _accountRestService.GetByTypeId(new BrokerRequest()
            {
                AccountTypeId = 2
            });

            _componentService.SwitchState(ref _assignModalState);
        }
        catch (Exception e)
        {

        }
    }

    private async Task OnSelected(string id)
    {
        ExecutorRequest.AssignedTo = id;
    }

    private async Task StartExecutorFlow()
    {
        try
        {
            LoadingHandler.StartLoading();

            ExecutorRequest.CustomerId = CustomerId;
            var response = await _flowRestService.CreateControl(ExecutorRequest);
            await RefreshAsync();
        }
        catch (Exception e)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task GoToParent(long parentId)
    {
        List<PreviousParentDto> previousParents = [];

        foreach (var item in PreviousParents)
        {
            Console.WriteLine(item.ParentId);

            if (item.ParentId == parentId) break;

            previousParents.Add(item);
        }

        PreviousParents = previousParents.DistinctBy(c => c.ParentId).ToList();
        await FetchDocumentAsync(parentId);
    }

    private async Task GetVersionHistory(long documentId)
    {
    }

    private async Task Download(long documentId, string documentName)
    {
        try
        {
            HttpResponseMessage response = await _documentRestService.Download(documentId);

            if (response.IsSuccessStatusCode)
            {
                // Read the content as stream
                await using var stream = await response.Content.ReadAsStreamAsync();
                var buffer = new byte[response.Content.Headers.ContentLength ?? 0];
                await stream.ReadAsync(buffer);
                await _jsRuntime.InvokeVoidAsync("downloadFileFromStream", documentName, buffer);
            }
        }
        catch (Exception e)
        {
            _toastService.ShowToast(ToastLevel.Error, "Failed to download file");
        }
    }

    private sealed class PreviousParentDto
    {
        public long ParentId { get; set; }
        public string Parent { get; set; } = string.Empty;
    }
}