using Blazored.Toast.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using WillApp.Client.Core;
using WillApp.Client.Core.Http;
using WillApp.Client.Core.Http.Contracts;
using WillApp.Client.Core.Http.Contracts.Requests;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Services;

namespace WillApp.Client.Components;

public sealed partial class ExecutorFlowItem
{
    [Inject] public INavigatorService Navigator { get; set; }
    [Inject] public IFlowRestService FlowRestService { get; set; }
    [Inject] public IComponentService ComponentService { get; set; }
    [Inject] public IDocumentService DocumentService { get; set; }
    [Inject] public IDocumentRestService DocumentRestService { get; set; }
    [Inject] public IToastService ToastService { get; set; }

    [Parameter] public int FlowId { get; set; }

    private FlowDto FlowInfo { get; set; } = new();
    private FlowControlItemDto SelectedFlow { get; set; } = new();

    DocumentAddRequest AddRequest { get; set; } = new();
    DocumentUpdateRequest UpdateRequest { get; set; } = new();
    IBrowserFile _file;

    private bool _documentModalState;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            FlowInfo = await FlowRestService.GetOneFlow(FlowId);
        }
        catch (Exception e)
        {

        }
    }

    private async Task GetDataAsync()
        => FlowInfo = await FlowRestService.GetOneFlow(FlowId);

    private void OnDocumentSelected(FlowControlItemDto flowItem)
    {
        if (CurrentIdentity.IsCustomer) return;

        SelectedFlow = flowItem;
        ComponentService.SwitchState(ref _documentModalState);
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

    private async Task Download(long documentId, string documentName)
    {
        LoadingHandler.StartLoading();
        try
        {
            await DocumentService.DownloadAsync(documentId, documentName);
        }
        catch (Exception e)
        {
            ToastService.ShowError("Failed to download file at this time");
        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task AddDocument()
    {
        LoadingHandler.StartLoading();

        try
        {
            if (AddRequest.FileInfo.FileBytes.Length == 0)
            {
                ToastService.ShowWarning("Please make sure to upload a file");
                return;
            }

            AddRequest.FlowItemId = SelectedFlow.Id;
            AddRequest.CustomerId = FlowInfo.CustomerId;
            AddRequest.ParentId = SelectedFlow.Documents.Count > 0
                ? SelectedFlow.Documents[0].ParentId
                : 0L;

            var response = await DocumentRestService.UploadDocument(AddRequest);

            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                ToastService.ShowError("Failed to upload file");
                return;
            }

            await GetDataAsync();
            ToastService.ShowSuccess($"Successfully uploaded: {SelectedFlow.ControlItemLabel}");
            ComponentService.SwitchState(ref _documentModalState);
        }
        catch (Exception)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task UpdateStage(int id, bool applicable)
    {
        if (CurrentIdentity.IsCustomer) return;

        try
        {
            var response = await FlowRestService.UpdateStage(new UpdateFlowStageRequest()
            {
                Id = id,
                FlowControlId = FlowInfo.Id,
                Applicable = applicable
            });

            if (!response.IsSuccessStatusCode)
            {

            }


            await GetDataAsync();
        }
        catch (Exception e)
        {

        }
    }
}