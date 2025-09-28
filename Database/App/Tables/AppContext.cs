using Cassandra.Data.Linq;
using Microsoft.EntityFrameworkCore;

namespace CassandraTrial.Database.App.Tables;

public class AppContext
{
    private readonly Cassandra.ISession _session;
    public AppContext(Cassandra.ISession session)
    {
        _session = session;
    }
    public Table<Message.Table> Messages => new(_session);
}
