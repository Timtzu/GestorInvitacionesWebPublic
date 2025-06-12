using Microsoft.AspNetCore.Components;

namespace InvitacionesWeb.Client.Model.Modal
{
    public class FormService
    {
        public event Action OnShow;
        public event Action OnHide;

        public RenderFragment CurrentForm { get; set; }

        public void ShowModal(RenderFragment form)
        {
            CurrentForm = form;
            OnShow?.Invoke();
        }

        public void HideModal()
        {
            OnHide?.Invoke();
        }
    }
}
