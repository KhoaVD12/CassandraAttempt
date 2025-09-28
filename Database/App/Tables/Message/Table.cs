using Cassandra.Mapping.Attributes;

namespace CassandraTrial.Database.App.Tables.Message;
[Table("messages")]
public class Table
{
    [PartitionKey]
    public Guid Id { get; set; }
    public string Content { get; set; }=string.Empty;
    public string Receiver { get; set; }=string.Empty;
    public string Sender { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }

}
