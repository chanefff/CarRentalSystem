using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CarRentalSystem.Models.Models;

public class Car
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    public string Brand { get; set; } = null!;
    public string Model { get; set; } = null!;
    public decimal PricePerDay { get; set; }
    public bool IsAvailable { get; set; }
}
