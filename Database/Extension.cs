using Cassandra;
using Microsoft.EntityFrameworkCore;

namespace CassandraTrial.Database;

public static class Extension
{
    public static IServiceCollection AddCassandra(this IServiceCollection services)
    {
        Cluster cluster = Cluster.Builder()
                .AddContactPoint("localhost")
                .WithPort(int.Parse("9042"))
                .Build();

        Cassandra.ISession session = cluster.Connect("test");
        services.AddSingleton<App.Tables.AppContext>();
        services.AddSingleton<Cassandra.ISession>(session);

        return services;

    }
}
