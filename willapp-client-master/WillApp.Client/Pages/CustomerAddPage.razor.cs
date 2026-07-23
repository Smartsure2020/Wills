using Microsoft.AspNetCore.Components;
using WillApp.Client.Core.Services;

namespace WillApp.Client.Pages;

// Retired: this page used to host the legacy single-Wishes-dropdown customer-creation flow.
// It is kept only as a redirect target so old links/bookmarks land somewhere useful instead of
// 404ing, and so there is exactly one functional customer-creation workflow (Will Intake).
public sealed partial class CustomerAddPage
{
    [Inject] private INavigatorService _navigator { get; set; } = null!;

    protected override void OnInitialized()
        => _navigator.GoToWillIntakeCreate();
}
