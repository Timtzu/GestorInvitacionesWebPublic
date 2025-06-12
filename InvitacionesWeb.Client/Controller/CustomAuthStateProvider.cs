using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace InvitacionesWeb.Client.Controller
{
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        private readonly HttpClient _httpClient;
        private AuthenticationState _cachedAuthState;
        private NavigationManager _navigationManager;
        private string? baseUrl { get; set; }

        public CustomAuthStateProvider(HttpClient httpClient, NavigationManager nav)
        {
            _httpClient = httpClient;
            _navigationManager = nav;
            baseUrl = _navigationManager.BaseUri;

        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            if (_cachedAuthState == null)
            {
                await RefreshAuthenticationStateAsync();
            }
            return _cachedAuthState;
        }

        public async Task RefreshAuthenticationStateAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{baseUrl}api/auth/user-claims");
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("SIS SE PUDO");
                    var claims = await response.Content.ReadFromJsonAsync<List<ClaimDto>>();
                    var identity = new ClaimsIdentity(
                        claims?.Select(c => new Claim(c.Type, c.Value)),
                        "cookie"
                    );
                    var principal = new ClaimsPrincipal(identity);
                    _cachedAuthState = new AuthenticationState(principal);
                }
                else
                {
                    _cachedAuthState = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
                }
            }
            catch
            {
                _cachedAuthState = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }
            NotifyAuthenticationStateChanged(Task.FromResult(_cachedAuthState));
        }

        public void NotifyUserLogout()
        {
            _cachedAuthState = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            NotifyAuthenticationStateChanged(Task.FromResult(_cachedAuthState));
        }
    }

    public class ClaimDto
    {
        public string Type { get; set; }
        public string Value { get; set; }
    }
}
