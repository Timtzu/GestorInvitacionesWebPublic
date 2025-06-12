using InvitacionesWeb.Client.Model;
using Microsoft.Extensions.Options;

namespace InvitacionesWeb.DbService
{
    public class ClienteRepository : MongoRepositoryBase<Cliente>
    {
        public ClienteRepository(IOptions<MongoDbSettings> mongoDbSettings)
            : base(mongoDbSettings, "Cliente")
        {
        }
    }
}
