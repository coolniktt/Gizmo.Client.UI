using System.Threading.Tasks;
using Gizmo.UI.Services;
using Gizmo.Web.Components;
using Microsoft.AspNetCore.Components;

namespace Gizmo.Client.UI.Components
{
    public partial class PrayerTimesDialog : CustomDOMComponentBase
    {
        [Parameter]
        public DialogDisplayOptions DisplayOptions { get; set; }

        [Parameter]
        public EventCallback<EmptyComponentResult> ResultCallback { get; set; }

        private Task CloseAsync()
        {
            return ResultCallback.InvokeAsync();
        }
    }
}
