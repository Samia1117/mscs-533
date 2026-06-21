using SQLite;

namespace LocationHeatMap.Models;

/// <summary>
/// A single recorded GPS position saved to the local SQLite database.
/// </summary>
[Table("location_points")]
public class LocationPoint
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    // stored as UTC
    public DateTime Timestamp { get; set; }
}
