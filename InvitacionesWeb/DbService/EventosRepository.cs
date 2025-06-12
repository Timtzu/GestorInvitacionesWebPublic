using InvitacionesWeb.Model;
using Microsoft.Extensions.Options;

namespace InvitacionesWeb.DbService
{
    public class EventosRepository : MongoRepositoryBase<Evento>
    {
        public EventosRepository(IOptions<MongoDbSettings> mongoDbSettings)
            : base(mongoDbSettings, "Evento")
    {
    }
}
}
