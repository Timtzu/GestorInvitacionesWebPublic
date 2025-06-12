using Microsoft.AspNetCore.Components;

namespace InvitacionesWeb.Client.Model.Modal
{
    public class DetallesService
    {
        public event Action OnChange;

        public bool IsVisible { get; private set; }
        public string toString { get; private set; } = "No hay detalles.";
        public string EntityName { get; private set; } = "Entidad";
        public EventCallback OnDelete { get; private set; }
        public EventCallback OnUpdate { get; private set; }

        public void Show(string message = null, string entidad = null, EventCallback? onDelete = null, EventCallback? onUpdate = null)
        {
            IsVisible = true;
            toString = message ?? toString;
            EntityName = entidad ?? EntityName;
            OnDelete = onDelete ?? default;
            OnUpdate = onUpdate ?? default;
            NotifyStateChanged();
        }

        public void Hide()
        {
            IsVisible = false;
            OnDelete = default;
            OnUpdate = default;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
