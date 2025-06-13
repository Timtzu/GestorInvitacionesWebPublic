namespace InvitacionesWeb.Client.Model
{
    public class AuditLogRequest
    {
        public string? Action { get; set; }
        public string? CollectionName { get; set; }
        public object? ChangeDocument { get; set; }
    }
}
