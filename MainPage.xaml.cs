using Microsoft.Maui.Controls.Maps;
using System;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Controls;
using System.Threading.Tasks;
using System.Threading;
using LocationHeatmapApp.Services;
using LocationHeatmapApp.Views;

namespace LocationHeatmapApp;

public partial class MainPage : ContentPage
{
    CancellationTokenSource? cts;
    readonly LocationService _locationService;
    readonly AppDatabase _db;

    public MainPage()
    {
        InitializeComponent();
        _db = new AppDatabase(System.IO.Path.Combine(FileSystem.AppDataDirectory, "locations.db3"));
        _locationService = new LocationService(_db);
    }

    async void StartClicked(object sender, EventArgs e)
    {
        cts = new CancellationTokenSource();
        await _locationService.StartTrackingAsync(cts.Token);
        await DisplayAlert("Tracking", "Started location tracking.", "OK");
    }

    void StopClicked(object sender, EventArgs e)
    {
        cts?.Cancel();
        DisplayAlert("Tracking", "Stopped.", "OK");
    }

    async void ShowHeatmapClicked(object sender, EventArgs e)
    {
        // Clear existing pins/overlays
        MainMap.Pins.Clear();
        MainMap.MapElements.Clear();

        var points = await _db.GetAllLocationsAsync();
        // Add a pin for each saved location as demo; in production, use a custom renderer overlay
        foreach (var p in points)
        {
            var pin = new Pin
            {
                Label = p.Timestamp.ToString("g"),
                Location = new Location(p.Latitude, p.Longitude)
            };
            MainMap.Pins.Add(pin);
        }

        // Center map on the most recent location
        if (points.Count > 0)
        {
            var last = points[points.Count - 1];
            MainMap.MoveToRegion(MapSpan.FromCenterAndRadius(new Location(last.Latitude, last.Longitude), Distance.FromKilometers(1)));
        }

        // Simple heatmap visualization: draw circles with varying opacity using MapPolygons
        HeatMapRenderer.AddHeatMapPolygons(MainMap, points);
    }
}
