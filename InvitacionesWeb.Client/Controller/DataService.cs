using Blazored.Toast.Services;
using InvitacionesWeb.Client.Controller;
using InvitacionesWeb.Client.Model;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System.Text;
using System.Text.Json;


namespace InvitacionesWeb.Client.Controller
{
    public class DataService
    {
        private readonly HttpClient _httpClient;
        private readonly NavigationManager _navigationManager;
        private readonly JsonSerializerOptions _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        public string? _baseUrl;
        private readonly AuditLogClientService _audiLogService;

        // Shared data storage
        public List<Cliente> Clientes { get; private set; } = new List<Cliente>();
        public List<Empleado> Empleados { get; private set; } = new List<Empleado>();
        public List<InvitacionWeb> Invitaciones { get; private set; } = new List<InvitacionWeb>();
        public List<Usuario> Usuarios { get; private set; } = new List<Usuario>();

        private string _noIdImage = "1guHGFC3UUKJ2aR3RpchIniuV0xaGJTsF";
        private IToastService _toastService { get; set; }

        public DataService(HttpClient httpClient, NavigationManager navigationManager, AuditLogClientService auditLogService, IToastService toastService)
        {
            _httpClient = httpClient;
            _navigationManager = navigationManager;
            _baseUrl = _navigationManager.BaseUri;
            _audiLogService = auditLogService;
            _toastService = toastService;
        }

        // Reload all data in parallel
        public async Task ReloadAllAsync()
        {
            await Task.WhenAll(LoadClientesAsync(), LoadEmpleadosAsync(), LoadInvitacionesAsync());
        }

        // Generic helper method to save an entity
        private async Task<(bool Success, string? ErrorMessage)> SaveEntityAsync<T>(
            T entity, string endpoint, List<T> list, string pageName)
        {
            var json = JsonSerializer.Serialize(entity);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}{endpoint}", content);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                var newEntity = JsonSerializer.Deserialize<T>(responseJson, _options) ?? throw new InvalidOperationException("Deserialization returned null");
                list.Add(newEntity);
                ReloadPage(pageName);

                // Log the create action
                var id = newEntity.GetType().GetProperty("Id")?.GetValue(newEntity)?.ToString();
                if (!string.IsNullOrEmpty(id))
                {
                    try
                    {
                        await _audiLogService.LogChangeAsync("Create", typeof(T).Name, newEntity);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error logging create for {typeof(T).Name} with ID {id}: {ex.Message}");
                    }
                }
                _toastService.ShowSuccess("Se ha guardado el registro");
                return (true, null);
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                return (false, error);
            }
        }

        // Generic helper method to update an entity
        private async Task<(bool Success, string? ErrorMessage)> UpdateEntityAsync<T>(
            T entity, string endpoint, List<T> list, string pageName) where T : class
        {
            var id = entity.GetType().GetProperty("Id")?.GetValue(entity)?.ToString();
            if (string.IsNullOrEmpty(id))
            {
                return (false, "Entity ID cannot be null.");
            }
            var json = JsonSerializer.Serialize(entity);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_baseUrl}{endpoint}/{id}", content);
            if (response.IsSuccessStatusCode)
            {
                var oldEntity = list.Find(e => e.GetType().GetProperty("Id")?.GetValue(e)?.ToString() == id);
                if (oldEntity != null)
                {
                    int index = list.IndexOf(oldEntity);
                    list[index] = entity;
                }
                ReloadPage(pageName);

                // Log the update action
                try
                {
                    await _audiLogService.LogChangeAsync("Update", typeof(T).Name, entity);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error logging update for {typeof(T).Name} with ID {id}: {ex.Message}");
                }
                _toastService.ShowSuccess("Se ha actualizado el registro");
                return (true, null);
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                return (false, error);
            }
        }

        // Generic helper method to delete an entity
        private async Task<(bool Success, string? ErrorMessage)> DeleteEntityAsync<T>(
            T entity, string endpoint, List<T> list, string pageName) where T : class
        {
            var id = entity.GetType().GetProperty("Id")?.GetValue(entity)?.ToString();
            if (string.IsNullOrEmpty(id))
            {
                return (false, "Entity ID cannot be null.");
            }
            var response = await _httpClient.DeleteAsync($"{_baseUrl}{endpoint}/{id}");
            if (response.IsSuccessStatusCode)
            {
                list.Remove(entity);
                ReloadPage(pageName);

                // Log the delete action
                try
                {
                    await _audiLogService.LogChangeAsync("Delete", typeof(T).Name, entity);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error logging delete for {typeof(T).Name} with ID {id}: {ex.Message}");
                }
                _toastService.ShowInfo("Se ha eliminado el registro");
                return (true, "Se ha eliminado correctamente");
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                return (false, $"Error deleting entity: {error}");
            }
        }

        // CRUD for Cliente
        public async Task<(bool Success, string? ErrorMessage)> SaveClienteAsync(Cliente cliente)
        {
            return await SaveEntityAsync(cliente, "api/Cliente", Clientes, "clientes");
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateClientAsync(Cliente cliente)
        {
            return await UpdateEntityAsync(cliente, "api/Cliente", Clientes, "clientes");
        }

        public async Task<(bool Success, string? ErrorMessage)> EliminarCliente(Cliente cliente)
        {
            return await DeleteEntityAsync(cliente, "api/Cliente", Clientes, "clientes");
        }

        public async Task<(bool Success, string? ErrorMessage)> EliminarUsuario(Usuario usuario)
        {
            return await DeleteEntityAsync(usuario, "api/Auth", Usuarios, "usuarios");
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateUsuarioAsync(Usuario usuario)
        {
            return await UpdateEntityAsync(usuario, "api/Auth", Usuarios, "usuarios");
        }

        public async Task<(bool Success, string? ErrorMessage)> SaveUsuarioAsync(Usuario usuario)
        {
            return await SaveEntityAsync(usuario, "api/Auth/register", Usuarios, "usuarios");
        }

        // CRUD for Empleado
        public async Task<(bool Success, string? ErrorMessage)> SaveEmpleadoAsync(Empleado empleado, IBrowserFile? selectedFile = null)
        {
            string? imageId = _noIdImage; // Default image ID
            if (selectedFile != null)
            {
                var (success, uploadedImageId, errorMessage) = await UploadImageAsync(selectedFile, "api/imageupload/empleado");
                if (!success) return (false, errorMessage);
                imageId = uploadedImageId;
            }
            empleado.ImagenId = imageId;
            return await SaveEntityAsync(empleado, "api/empleado", Empleados, "empleados");
        }

        public async Task<(bool SuccessData, bool SuccessImage, string? ErrorMessage)> UpdateEmpledoAsync(Empleado empleado, IBrowserFile? selectedFile = null)
        {
            bool successImage = true;
            string? errorMessage = null;
            if (selectedFile != null)
            {
                var (success, uploadedImageId, uploadError) = await UploadImageAsync(selectedFile, "api/imageupload/empleado");
                if (!success)
                {
                    successImage = false;
                    errorMessage = uploadError;
                }
                else if (!string.IsNullOrEmpty(empleado.ImagenId) && !empleado.ImagenId.Equals(_noIdImage))
                {
                    var deleteResponse = await _httpClient.DeleteAsync($"{_baseUrl}api/imageupload/eliminarArchivo/{empleado.ImagenId}");
                    if (!deleteResponse.IsSuccessStatusCode)
                    {
                        successImage = false;
                        errorMessage = $"Error deleting old image: {await deleteResponse.Content.ReadAsStringAsync()}";
                    }
                    else
                    {
                        empleado.ImagenId = uploadedImageId;
                    }
                }
            }
            var (successData, dataError) = await UpdateEntityAsync(empleado, "api/Empleado", Empleados, "empleados");
            if (!successData) errorMessage = dataError;
            return (successData, successImage, errorMessage);
        }

        public async Task<(bool Success, string? ErrorMessage)> EliminarEmpleado(Empleado empleado)
        {
            if (!string.IsNullOrEmpty(empleado.ImagenId) && !empleado.ImagenId.Equals(_noIdImage))
            {
                var deleteImageResponse = await _httpClient.DeleteAsync($"{_baseUrl}api/imageupload/eliminarArchivo/{empleado.ImagenId}");
                if (!deleteImageResponse.IsSuccessStatusCode)
                {
                    return (false, $"Error deleting image: {await deleteImageResponse.Content.ReadAsStringAsync()}");
                }
            }
            return await DeleteEntityAsync(empleado, "api/Empleado", Empleados, "empleados");
        }

        // CRUD for InvitacionWeb
        public async Task<(bool Success, string? ErrorMessage)> SaveInvitacionAsync(InvitacionWeb invitacionWeb, IBrowserFile? selectedFile = null)
        {
            string? imageId = null;
            if (selectedFile != null)
            {
                var (success, uploadedImageId, errorMessage) = await UploadImageAsync(selectedFile, "api/imageupload/invitacion");
                if (!success) return (false, errorMessage);
                imageId = uploadedImageId;
            }
            else
            {
                try
                {
                    var payload = new { url = invitacionWeb.Url };
                    var jsonContent = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
                    var response = await _httpClient.PostAsync($"{_baseUrl}api/imageupload/screenshot/invitacion", jsonContent);
                    if (!response.IsSuccessStatusCode) return (false, "Error al capturar la pantalla");
                    imageId = await response.Content.ReadAsStringAsync();
                }
                catch (Exception ex)
                {
                    return (false, $"Error al capturar la pantalla: {ex.Message}");
                }
            }
            invitacionWeb.IdImage = imageId;
            return await SaveEntityAsync(invitacionWeb, "api/InvitacionWeb", Invitaciones, "invitacionesweb");
        }

        public async Task<(bool SuccessData, bool SuccessImage, string? ErrorMessage)> UpdateInvitacionAsync(InvitacionWeb invitacion, IBrowserFile? selectedFile = null)
        {
            bool successImage = true;
            string? errorMessage = null;
            if (selectedFile != null)
            {
                var (success, uploadedImageId, uploadError) = await UploadImageAsync(selectedFile, "api/imageupload/invitacion");
                if (!success)
                {
                    successImage = false;
                    errorMessage = uploadError;
                }
                else if (!string.IsNullOrEmpty(invitacion.IdImage))
                {
                    var deleteResponse = await _httpClient.DeleteAsync($"{_baseUrl}api/imageupload/eliminarArchivo/{invitacion.IdImage}");
                    if (!deleteResponse.IsSuccessStatusCode)
                    {
                        successImage = false;
                        errorMessage = $"Error deleting old image: {await deleteResponse.Content.ReadAsStringAsync()}";
                    }
                    else
                    {
                        invitacion.IdImage = uploadedImageId;
                    }
                }
            }
            var (successData, dataError) = await UpdateEntityAsync(invitacion, "api/InvitacionWeb", Invitaciones, "invitacionesweb");
            if (!successData) errorMessage = dataError;
            return (successData, successImage, errorMessage);
        }

        public async Task<(bool Success, string? ErrorMessage)> EliminarInvitacion(InvitacionWeb invitacion)
        {
            if (!string.IsNullOrEmpty(invitacion.IdImage))
            {
                var deleteImageResponse = await _httpClient.DeleteAsync($"{_baseUrl}api/imageupload/eliminarArchivo/{invitacion.IdImage}");
                if (!deleteImageResponse.IsSuccessStatusCode)
                {
                    return (false, $"Error deleting image: {await deleteImageResponse.Content.ReadAsStringAsync()}");
                }
            }
            return await DeleteEntityAsync(invitacion, "api/InvitacionWeb", Invitaciones, "invitacionesweb");
        }

        // Image upload helper
        public async Task<(bool Success, string? ImageId, string? ErrorMessage)> UploadImageAsync(IBrowserFile selectedFile, string partialUrl)
        {
            if (selectedFile == null) return (false, null, "No file provided for upload.");
            var formData = new MultipartFormDataContent();
            var fileContent = new StreamContent(selectedFile.OpenReadStream());
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(selectedFile.ContentType);
            formData.Add(fileContent, "image", selectedFile.Name);
            var response = await _httpClient.PostAsync($"{_baseUrl}{partialUrl}", formData);
            if (response.IsSuccessStatusCode)
            {
                var imageId = await response.Content.ReadAsStringAsync();
                return (true, imageId, null);
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                return (false, null, $"Image upload failed: {error}");
            }
        }

        // Load data methods
        public async Task LoadClientesAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}api/Cliente");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                Clientes = JsonSerializer.Deserialize<List<Cliente>>(json, _options) ?? new List<Cliente>();
            }
        }

        public async Task LoadUsuariosAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}api/Auth");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                Usuarios = JsonSerializer.Deserialize<List<Usuario>>(json, _options) ?? new List<Usuario>();
            }
        }

        public async Task LoadEmpleadosAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}api/empleado");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                Empleados = JsonSerializer.Deserialize<List<Empleado>>(json, _options) ?? new List<Empleado>();
            }
        }

        public async Task LoadInvitacionesAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}api/InvitacionWeb");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                Invitaciones = JsonSerializer.Deserialize<List<InvitacionWeb>>(json, _options) ?? new List<InvitacionWeb>();
            }
        }

        // Page navigation
        public void ReloadPage(string page)
        {
            string navgacion = "clientes";
            if (page.Equals(navgacion))
            {
                navgacion = "empleados";
            }
            _navigationManager.NavigateTo(_baseUrl + navgacion);
            _navigationManager.NavigateTo($"{_baseUrl}{page}");
        }

        public void ClearCache()
        {
            Clientes.Clear();
            Empleados.Clear();
            Invitaciones.Clear();
            Usuarios.Clear();
        }

        public async Task LogOut()
        {
            try
            {
                ClearCache();
                var response = await _httpClient.PostAsync($"{_baseUrl}api/Auth/logout", null);
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Logout API failed: {await response.Content.ReadAsStringAsync()}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Logout error: {ex.Message}");
            }
            _navigationManager.NavigateTo(_baseUrl!, forceLoad: true);
        }
    }
}