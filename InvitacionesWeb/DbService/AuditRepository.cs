using InvitacionesWeb.Client.Model;
using Microsoft.Extensions.Options;

namespace InvitacionesWeb.DbService
{
    public class AuditRepository : MongoRepositoryBase<AuditLog>
    {
        public AuditRepository(IOptions<MongoDbSettings> mongoDbSettings)
            : base(mongoDbSettings, "AuditLogs")
        {
        }
    }
}
