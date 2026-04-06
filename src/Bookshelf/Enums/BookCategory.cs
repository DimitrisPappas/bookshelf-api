using System.Text.Json.Serialization;

namespace Bookshelf.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum BookCategory
{
    Fantasy,
    Scifi,
    Mystery,
    Science,
    Cooking
}