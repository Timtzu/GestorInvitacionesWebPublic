using InvitacionesWeb.Client.Model;
using Microsoft.AspNetCore.Components;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace InvitacionesWeb.Client.Controller
{
    public class AuditLogClientService
    {
        private readonly HttpClient _httpClient;
        private readonly NavigationManager _navigationManager;

        public AuditLogClientService(HttpClient httpClient, NavigationManager navigation)
        {
            _httpClient = httpClient;
            _navigationManager = navigation;
        }

        public async Task LogChangeAsync(string action, string collectionName, object changeDetails)
        {
            var request = new AuditLogRequest
            {
                Action = action,
                CollectionName = collectionName,
                ChangeDocument = changeDetails
            };
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_navigationManager.BaseUri}api/AuditLog", content);
            response.EnsureSuccessStatusCode();
        }
    }
}
