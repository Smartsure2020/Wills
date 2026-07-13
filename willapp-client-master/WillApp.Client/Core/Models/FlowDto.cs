namespace WillApp.Client.Core.Models;

public sealed class FlowDto
{
    public int Id { get; set; }
    public int FlowTypeId { get; set; }
    public string FlowType { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string Customer { get; set; } = string.Empty;
    public string AssignedTo { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }

    public FlowControlItemDto CurrentStage =>  Items.LastOrDefault(c => c.CheckedDate != null)
                                               ?? Items.FirstOrDefault() ?? new FlowControlItemDto();

    public List<FlowControlItemDto> Items { get; set; } = [];
}

public sealed class FlowControlItemDto
{
    public int Id { get; set; }
    public int FlowControlId { get; set; }
    public int FlowControlItemId { get; set; }
    public string ControlItemLabel { get; set; } = string.Empty;
    public string ControlItemDescription { get; set; } = string.Empty;
    public DateTime? CheckedDate { get; set; }
    public string? CheckedBy { get; set; }
    public string Checker { get; set; } = string.Empty;
    public bool Applicable { get; set; }
    public int OrderBy { get; set; }
    public List<FlowItemDocumentResponse> Documents { get; set; } = [];
}

public sealed class FlowItemDocumentResponse
{
    public long DocumentId { get; set; }
    public long ParentId { get; set; }
    public int FlowItemId { get; set; }
    public string DocumentName { get; set; } = string.Empty;
    public bool IsFolder { get; set; }
}