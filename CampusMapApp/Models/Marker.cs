namespace CampusMapApp.Models;

internal class Marker
{
    private String Name { get; set; } = string.Empty;
    private string Description { get; set; } = string.Empty;
    private float Longitude { get; }
    private float Latitude { get; }
}
