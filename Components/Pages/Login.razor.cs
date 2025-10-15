using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.JSInterop;

namespace BlazorApp1.Components.Pages
{
    public partial class Login
    {
        [Inject] private NavigationManager Navigation { get; set; }


        [Parameter]
        public string? InitialUsername { get; set; }

        private string Username { get; set; } = string.Empty;
        private string Password { get; set; } = string.Empty;
        private string Message { get; set; } = string.Empty;

        protected override void OnParametersSet()
        {
            // Set the initial username if provided
            if (!string.IsNullOrEmpty(InitialUsername))
            {
                Username = InitialUsername;
            }
        }
        protected override async void OnInitialized()
        {
            
        }
        private async Task HandleLogin()
        {
            var mes = await _sample.demo();
            _data.Name = "Veera";
            _data.Description = "This is a sample description.";
            await Session.SetAsync("UserName", "Manimaran");
            await ProtectedSessionStore.SetAsync("myKey", "myValue");
            Navigation.NavigateTo("/Home");
            //await JSRuntime.InvokeVoidAsync("alert", mes);

            //if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            //{
            //    Message = "Please enter both username and password.";
            //    await JSRuntime.InvokeVoidAsync("alert", "Please enter both username and password.");
            //}
            //else
            //{
            //    Message = $"Welcome, {Username}!";
            //    await JSRuntime.InvokeVoidAsync("alert", $"Welcome, {Username}!");
            //}
        }
    }
}
