using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace CampusMapApp.Models;

internal class Marker
{
    public String Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public float Longitude { get; }
    public float Latitude { get; }

    public Marker(string name, string description, float longitude, float latitude)
    {
        Name = name;
        Description = description;
        Longitude = longitude;
        Latitude = latitude;
    }
}

[JsonSerializable(typeof(Marker))]
internal sealed partial class MarkerContext : JsonSerializerContext
{

}