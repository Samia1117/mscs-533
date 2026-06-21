using SQLite;
using LocationHeatMap.Models;

namespace LocationHeatMap.Services;

/// <summary>
/// Handles reading and writing LocationPoints to a local SQLite database.
/// </summary>
public class LocationDatabase
{
    private SQLiteAsyncConnection? _db;

    private async Task InitAsync()
    {
        if (_db is not null)
            return;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "locations.db3");
        _db = new SQLiteAsyncConnection(dbPath);
        await _db.CreateTableAsync<LocationPoint>();
    }

    public async Task SaveAsync(LocationPoint point)
    {
        await InitAsync();
        await _db!.InsertAsync(point);
    }

    public async Task<List<LocationPoint>> GetAllAsync()
    {
        await InitAsync();
        return await _db!.Table<LocationPoint>()
                         .OrderBy(p => p.Timestamp)
                         .ToListAsync();
    }

    public async Task ClearAsync()
    {
        await InitAsync();
        await _db!.DeleteAllAsync<LocationPoint>();
    }
}
