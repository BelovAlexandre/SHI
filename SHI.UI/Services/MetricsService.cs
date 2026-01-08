using Microsoft.JSInterop;

namespace SHI.UI.Services
{
    public class MetricsService
    {
        private readonly IJSRuntime _jsRuntime;

        public MetricsService(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public async Task InvokeMetricsAsync()
        {
            await _jsRuntime.InvokeVoidAsync("initMetrics");
        }
    }
}
