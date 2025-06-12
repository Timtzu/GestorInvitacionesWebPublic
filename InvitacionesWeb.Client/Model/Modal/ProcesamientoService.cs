namespace InvitacionesWeb.Client.Model.Modal
{
    public class ProcesamientoService
    {
        public event Action OnChange;

        public bool IsVisible { get; private set; }
        public string Message { get; private set; } = "Processing, please wait...";

        public void Show(string message = null)
        {
            IsVisible = true;
            Message = message ?? Message;
            NotifyStateChanged();
        }

        public void Hide()
        {
            IsVisible = false;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
