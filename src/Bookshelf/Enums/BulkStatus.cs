using System.Text.Json.Serialization;

namespace Bookshelf.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum BulkStatus
{
    Queued,
    InProgress,
    Completed,
    NotFound
}