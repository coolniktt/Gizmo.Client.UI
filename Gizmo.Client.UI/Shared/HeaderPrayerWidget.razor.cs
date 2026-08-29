using System.Collections.Generic;
using System.Threading.Tasks;
using Gizmo.Client.UI.Components;
using Gizmo.Client.UI.Services;
using Gizmo.UI.Services;
using Gizmo.Web.Components;
using Microsoft.AspNetCore.Components;

namespace Gizmo.Client.UI
{
    public partial class HeaderPrayerWidget : CustomDOMComponentBase
    {
        [Inject]
        IClientDialogService DialogService { get; set; }

        private async Task ShowPrayerTimesAsync()
        {
            await DialogService.ShowDialogAsync<PrayerTimesDialog>(
                new Dictionary<string, object>(),
                new DialogDisplayOptions
                {
                    Closable = true,
                    CloseOnClick = false
                });
        }
    }
}
