using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using LocationHeatMap.Models;
using LocationHeatMap.Services;

namespace LocationHeatMap.Views;

public partial class MapPage : ContentPage
{
    private readonly LocationTrackingService _tracker;
    private readonly LocationDatabase _db;

    // How often to poll for a new GPS position
    private static readonly TimeSpan TrackingInterval = TimeSpan.FromSeconds(5);

    public MapPage(LocationTrackingService tracker, LocationDatabase db)
    {
        InitializeComponent();
        _tracker = tracker;
        _db = db;

        _tracker.LocationRecorded += OnLocationRecorded;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Load any previously saved points when the page opens
        await LoadExistingPointsAsync();
    }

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
            await DisplayAlert("Permission needed", "Location access is required to track your route.", "OK");
        }
    }

    private void OnStopClicked(object sender, EventArgs e)
    {
        _tracker.Stop();
        StartButton.IsEnabled = true;
        StopButton.IsEnabled = false;
        StatusLabel.Text = "Tracking stopped";
    }

    private async void OnClearClicked(object sender, EventArgs e)
    {
        bool confirmed = await DisplayAlert("Clear data", "Delete all recorded location points?", "Yes", "Cancel");
        if (!confirmed) return;

        await _db.ClearAsync();
        TheMap.Pins.Clear();
        // TODO: also clear heat map overlay once that layer exists
        StatusLabel.Text = "Cleared";
    }

    // Called from the tracking service background loop - must marshal to UI thread
    private void OnLocationRecorded(LocationPoint point)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            AddPinToMap(point);
            // TODO: refresh heat map overlay here
        });
    }

    private async Task LoadExistingPointsAsync()
    {
        var points = await _db.GetAllAsync();
        foreach (var p in points)
            AddPinToMap(p);
    }

    private void AddPinToMap(LocationPoint point)
    {
        // For now, each point is a plain pin. The heat map visualization
        // layer (drawing colored circles with opacity based on density)
        // will replace/supplement this in the next commit.
        var pin = new Pin
        {
            Label = point.Timestamp.ToLocalTime().ToString("HH:mm:ss"),
            Location = new Location(point.Latitude, point.Longitude),
            Type = PinType.Place
        };
        TheMap.Pins.Add(pin);

        // Keep the map centered on the latest point
        TheMap.MoveToRegion(MapSpan.FromCenterAndRadius(
            new Location(point.Latitude, point.Longitude),
            Distance.FromMeters(500)));
    }
}
