using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using LocationHeatMap.Models;
using LocationHeatMap.Services;

namespace LocationHeatMap.Views;

public partial class MapPage : ContentPage
{
    private readonly LocationTrackingService _tracker;
    private readonly LocationDatabase _db;
    private readonly HeatMapDrawable _drawable = new();

    // All recorded points kept in memory so we can redraw without a DB round-trip
    private readonly List<LocationPoint> _points = new();

    // How often the GPS polls for a new position
    private static readonly TimeSpan TrackingInterval = TimeSpan.FromSeconds(5);

    public MapPage(LocationTrackingService tracker, LocationDatabase db)
    {
        InitializeComponent();
        _tracker = tracker;
        _db = db;

        HeatMapOverlay.Drawable = _drawable;
        _tracker.LocationRecorded += OnLocationRecorded;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Reproject circles whenever the user pans or zooms
        TheMap.PropertyChanged += OnMapPropertyChanged;
        await LoadExistingPointsAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        TheMap.PropertyChanged -= OnMapPropertyChanged;
    }

    // --- Button handlers ---

    private async void OnStartClicked(object sender, EventArgs e)
    {
        try
        {
            await _tracker.StartAsync(TrackingInterval);
            StartButton.IsEnabled = false;
            StopButton.IsEnabled = true;
            StatusLabel.Text = "Tracking...";
        }
        catch (PermissionException)
        {
            await DisplayAlert("Permission needed",
                "Location access is required to track your route.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private void OnStopClicked(object sender, EventArgs e)
    {
        _tracker.Stop();
        StartButton.IsEnabled = true;
        StopButton.IsEnabled = false;
        StatusLabel.Text = $"Stopped — {_points.Count} points recorded";
    }

    private async void OnClearClicked(object sender, EventArgs e)
    {
        bool confirmed = await DisplayAlert("Clear data",
            "Delete all recorded location points?", "Yes", "Cancel");
        if (!confirmed) return;

        await _db.ClearAsync();
        _points.Clear();
        RefreshHeatMap();
        StatusLabel.Text = "Cleared";
    }

    // --- Location events ---

    // Called on the tracker's background thread — marshal to UI thread
    private void OnLocationRecorded(LocationPoint point)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            _points.Add(point);
            CenterMapOn(point);
            RefreshHeatMap();
            StatusLabel.Text = $"Tracking... {_points.Count} points";
        });
    }

    // --- Map region changes ---

    private void OnMapPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Microsoft.Maui.Controls.Maps.Map.VisibleRegion))
            RefreshHeatMap();
    }

    // --- Heat map ---

    private void RefreshHeatMap()
    {
        _drawable.Points = _points.AsReadOnly();
        _drawable.VisibleRegion = TheMap.VisibleRegion;
        HeatMapOverlay.Invalidate();
    }

    // --- Helpers ---

    private async Task LoadExistingPointsAsync()
    {
        var saved = await _db.GetAllAsync();
        _points.Clear();
        _points.AddRange(saved);

        if (_points.Count > 0)
        {
            ZoomToFit(_points);
            RefreshHeatMap();
            StatusLabel.Text = $"{_points.Count} points loaded";
        }
    }

    // Zooms the map to show all recorded points with a bit of padding
    private void ZoomToFit(IList<LocationPoint> pts)
    {
        if (pts.Count == 0) return;

        double minLat = pts.Min(p => p.Latitude);
        double maxLat = pts.Max(p => p.Latitude);
        double minLon = pts.Min(p => p.Longitude);
        double maxLon = pts.Max(p => p.Longitude);

        double centerLat = (minLat + maxLat) / 2;
        double centerLon = (minLon + maxLon) / 2;

        // Add 30% padding around the bounding box so points aren't at the edges
        double latSpan = Math.Max(maxLat - minLat, 0.002) * 1.3;
        double lonSpan = Math.Max(maxLon - minLon, 0.002) * 1.3;

        TheMap.MoveToRegion(new MapSpan(new Location(centerLat, centerLon), latSpan, lonSpan));
    }

    private void CenterMapOn(LocationPoint point)
    {
        TheMap.MoveToRegion(MapSpan.FromCenterAndRadius(
            new Location(point.Latitude, point.Longitude),
            Distance.FromMeters(300)));
    }

    // Generates a fake walking route so the heat map renders without needing a real device.
    // Route traces a loop through Central Park, NYC, with clusters at spots where the
    // user "stopped" — those areas show as red/orange, the rest as blue/green.
    private async void OnSeedDemoClicked(object sender, EventArgs e)
    {
        if (_points.Count > 0)
        {
            bool confirmed = await DisplayAlert("Seed demo data",
                "This will add fake points on top of existing data. Continue?", "Yes", "Cancel");
            if (!confirmed) return;
        }

        var rng = new Random(42);
        var now = DateTime.UtcNow;
        var batch = new List<LocationPoint>();

        // Roughly traces a loop through Central Park, NYC
        // Each segment is a straight walk; clusters simulate stopping at a landmark
        void AddWalk(double fromLat, double fromLon, double toLat, double toLon, int steps)
        {
            for (int i = 0; i < steps; i++)
            {
                double t = (double)i / steps;
                batch.Add(new LocationPoint
                {
                    Latitude  = fromLat + (toLat - fromLon) * t + (rng.NextDouble() - 0.5) * 0.0002,
                    Longitude = fromLon + (toLon - fromLon) * t + (rng.NextDouble() - 0.5) * 0.0002,
                    Timestamp = now.AddSeconds(-batch.Count * 5)
                });
            }
        }

        void AddCluster(double lat, double lon, int count)
        {
            for (int i = 0; i < count; i++)
                batch.Add(new LocationPoint
                {
                    Latitude  = lat + (rng.NextDouble() - 0.5) * 0.0004,
                    Longitude = lon + (rng.NextDouble() - 0.5) * 0.0004,
                    Timestamp = now.AddSeconds(-batch.Count * 5)
                });
        }

        // South entrance → Bethesda Fountain (cluster) → Reservoir → Great Lawn (cluster) → back south
        AddWalk(40.7678, -73.9718, 40.7736, -73.9712, 20); // walk north along west side
        AddCluster(40.7736, -73.9712, 25);                  // stop at Bethesda Fountain
        AddWalk(40.7736, -73.9712, 40.7806, -73.9654, 20); // walk to Reservoir
        AddCluster(40.7806, -73.9654, 15);                  // pause at Reservoir
        AddWalk(40.7806, -73.9654, 40.7812, -73.9580, 15); // cross to Great Lawn
        AddCluster(40.7812, -73.9580, 30);                  // long stop at Great Lawn
        AddWalk(40.7812, -73.9580, 40.7678, -73.9600, 25); // walk back south on east side

        foreach (var p in batch)
            await _db.SaveAsync(p);

        _points.AddRange(batch);
        CenterMapOn(batch[batch.Count / 2]);
        RefreshHeatMap();
        StatusLabel.Text = $"{batch.Count} demo points added";
    }
}
