using LocationHeatMap.Models;

namespace LocationHeatMap.Services;

/// <summary>
/// Polls the device GPS and saves each new position to the database.
/// </summary>
public class LocationTrackingService
{
    private readonly LocationDatabase _db;
    private CancellationTokenSource? _cts;

    public LocationTrackingService(LocationDatabase db)
    {
        _db = db;
    }

    public bool IsTracking => _cts is not null && !_cts.IsCancellationRequested;

    // Fired each time a new point is saved so the map view can update itself
    public event Action<LocationPoint>? LocationRecorded;

    // TODO (next commit): replace polling interval with Geolocation.StartListeningForegroundAsync
    public async Task StartAsync(TimeSpan interval)
    {
        if (IsTracking) return;

        // Check / request permission before doing anything
        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
        if (status != PermissionStatus.Granted)
            status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

        if (status != PermissionStatus.Granted)
            throw new PermissionException("Location permission denied.");

        _cts = new CancellationTokenSource();
        _ = PollLoopAsync(interval, _cts.Token);
    }

    public void Stop()
    {
        _cts?.Cancel();
        _cts = null;
    }

    private async Task PollLoopAsync(TimeSpan interval, CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                var location = await Geolocation.GetLocationAsync(new GeolocationRequest
                {
                    DesiredAccuracy = GeolocationAccuracy.Best,
                    Timeout = TimeSpan.FromSeconds(10)
                }, token);

                if (location is not null)
                {
                    var point = new LocationPoint
                    {
                        Latitude = location.Latitude,
                        Longitude = location.Longitude,
                        Timestamp = DateTime.UtcNow
                    };

                    await _db.SaveAsync(point);
                    LocationRecorded?.Invoke(point);
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                // Log and keep running rather than crashing the tracking loop
                System.Diagnostics.Debug.WriteLine($"Location error: {ex.Message}");
            }

            await Task.Delay(interval, token).ContinueWith(_ => { });
        }
    }
}
