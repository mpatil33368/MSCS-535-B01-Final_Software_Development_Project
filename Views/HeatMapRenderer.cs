using Microsoft.Maui.Controls.Maps;
using System.Collections.Generic;
using LocationHeatmapApp.Models;
using Microsoft.Maui.Graphics;

namespace LocationHeatmapApp.Views
{
    // Simple helper that creates translucent circle polygons to emulate a heatmap effect.
    // For production-quality heatmaps, a platform-specific custom renderer drawing tiles or overlays is recommended.
    public static class HeatMapRenderer
    {
        public static void AddHeatMapPolygons(Map map, List<LocationEntry> points)
        {
            if (points == null || points.Count == 0) return;

            // Group points into bins to reduce overlays (very naive approach)
            foreach (var p in points)
            {
                var polygon = new Polygon();
                // create a simple circle approximation using 12 points
                const int steps = 12;
                double radiusDegrees = 0.005; // ~500m depending on latitude; tune as needed
                for (int i = 0; i < steps; i++)
                {
                    double angle = i * (360.0 / steps);
                    double dx = radiusDegrees * System.Math.Cos(angle * System.Math.PI / 180.0);
                    double dy = radiusDegrees * System.Math.Sin(angle * System.Math.PI / 180.0);
                    polygon.Geopath.Add(new Location(p.Latitude + dy, p.Longitude + dx));
                }

                // Color with low alpha to allow overlapping to build 'heat'
                polygon.FillColor = Color.FromRgba(1.0f, 0.2f, 0.2f, 0.12f);
                polygon.StrokeColor = Color.FromRgba(1.0f, 0.2f, 0.2f, 0.12f);
                map.MapElements.Add(polygon);
            }
        }
    }
}
