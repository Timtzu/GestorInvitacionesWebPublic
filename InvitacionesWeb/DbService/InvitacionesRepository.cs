using InvitacionesWeb.Client.Model;
using Microsoft.Extensions.Options;

namespace InvitacionesWeb.DbService
{
    public class InvitacionesRepository : MongoRepositoryBase<InvitacionWeb>
    {
        public InvitacionesRepository(IOptions<MongoDbSettings> mongoDbSettings)
            : base(mongoDbSettings, "InvitacionWeb")
        {
        }
    }
}
