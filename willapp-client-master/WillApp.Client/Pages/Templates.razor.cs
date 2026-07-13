using Microsoft.AspNetCore.Components;
using WillApp.Client.Core.Http;
using WillApp.Client.Core.Http.Contracts.Requests;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Services;

namespace WillApp.Client.Pages;

public sealed partial class Templates
{
    [Inject] public IDocumentRestService DocumentRestService { get; set; }
    [Inject] public IComponentService ComponentService { get; set; }

	ParentDocumentDto ParentDocument { get; set; } = new();
	List<DocumentItemDto> DocumentItems { get; set; } = new();
	List<PreviousParentDto> PreviousParents { get; set; } = new();

	private bool _addModal;
	private string _documentName;

    protected override async Task OnInitializedAsync()
    {
		try
		{
			await FetchDocumentAsync(0);

		}
		catch (Exception)
		{

		}
    }

    private async Task FetchDocumentAsync(long documentId)
    {
	    ParentDocument = await DocumentRestService.GetTemplates(new TemplatesRequest()
	    {
		    ParentId = documentId
	    });

	    if (ParentDocument.ParentId != 0 && !PreviousParents.Select(c => c.ParentId).Contains(documentId))
	    {
		    PreviousParents.Add(new PreviousParentDto()
		    {
			    ParentId = ParentDocument.ParentId,
			    Parent = ParentDocument.Parent
		    });
	    }
    }

    private void AddItem()
    {
	    _documentName = string.Empty;
	    ComponentService.SwitchState(ref _addModal);
    }

    private async Task AddItemAsync()
    {
	    var response = await DocumentRestService.AddTemplateItem(new AddTemplateItemRequest()
	    {
		    ParentId = ParentDocument.ParentId,
		    FolderName = _documentName
	    });

	    ComponentService.SwitchState(ref _addModal);
	    await FetchDocumentAsync(ParentDocument.ParentId);
    }

    private async Task RemoveAsync(long templateId)
    {
	    var response = await DocumentRestService.RemoveTemplateItem(templateId);
	    await FetchDocumentAsync(ParentDocument.ParentId);
    }

    private async Task ClearPreviousDocs()
    {
	    PreviousParents.Clear();
	    await FetchDocumentAsync(0);
    }

    private async Task GoToParent(long parentId)
    {
	    List<PreviousParentDto> previousParents = [];

	    foreach (var item in PreviousParents)
	    {
		    if (item.ParentId == parentId) break;

		    previousParents.Add(item);
	    }

	    PreviousParents = previousParents;
	    await FetchDocumentAsync(parentId);
    }

    private sealed class PreviousParentDto
    {
	    public long ParentId { get; set; }
	    public string Parent { get; set; } = string.Empty;
    }
}
