using CampusMapApp.Models;

namespace CampusMapApp.Services;

internal class MarkerService
{
    public List<Marker> GetMarkers() => [
            new("Library", "The main library of the campus", 40.7128f, -74.0060f),
            new("Cafeteria", "The main dining area", 40.7138f, -74.0070f),
            new("Gym", "The campus gymnasium", 40.7148f, -74.0080f)
        ];
}
