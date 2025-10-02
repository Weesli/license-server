using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace LicenseServer.Models;
#pragma warning disable CS8618 // disable all warnings for IDEA
public class License
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; }
    public string Key { get; set; }
    public string UserId { get; set; }
    public string ProductId { get; set; }
    public List<string> IpAddresses { get; set; }
    public int MaxIpAddresses { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
}