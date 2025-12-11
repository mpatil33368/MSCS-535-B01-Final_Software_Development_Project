using Microsoft.Maui.Devices.Sensors;
using System;
using System.Threading;
using System.Threading.Tasks;
using LocationHeatmapApp.Models;

namespace LocationHeatmapApp.Services
{
    public class LocationService
    {
        readonly AppDatabase _db;

        public LocationService(AppDatabase db)
        {
            _db = db;
        }

        // Start a simple polling-based tracker that samples location every N seconds.
        public async Task StartTrackingAsync(CancellationToken token)
        {
            // Request permission is platform-specific; MAUI Essentials handles this in real apps.
            await Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        var request = new GeolocationRequest(GeolocationAccuracy.Best);
                        var location = await Geolocation.Default.GetLocationAsync(request, token);
                        if (location != null)
                        {
                            var entry = new LocationEntry
                            {
                                Latitude = location.Latitude,
                                Longitude = location.Longitude,
                                Timestamp = DateTime.UtcNow
                            };
                            await _db.SaveLocationAsync(entry);
                        }
                    }
                    catch (Exception ex)
                    {
                        // In production, handle permissions and errors appropriately.
                        System.Diagnostics.Debug.WriteLine($"Location error: {ex.Message}");
                    }

                    await Task.Delay(TimeSpan.FromSeconds(10), token);
                }
            }, token);
        }
    }
}
