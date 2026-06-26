using Microsoft.Maui.Maps;
using LocationHeatMap.Models;

namespace LocationHeatMap.Views;

/// <summary>
/// Draws semi-transparent circles on a canvas for each recorded location.
/// Where circles overlap (areas visited repeatedly), opacity builds up and
/// produces the heat map effect: cooler (blue) for sparse, hotter (red) for dense.
/// </summary>
public class HeatMapDrawable : IDrawable
{
    // Snapshot handed to us before each redraw
    public IReadOnlyList<LocationPoint> Points { get; set; } = Array.Empty<LocationPoint>();
    public MapSpan? VisibleRegion { get; set; }

    // Radius of each heat circle in screen pixels
    private const float CircleRadius = 18f;

    // Alpha per circle - low enough that isolated points look light,
    // but stacks up quickly in dense areas
    private const int CircleAlpha = 50;

    public void Draw(ICanvas canvas, RectF dirty)
    {
        if (VisibleRegion is null || Points.Count == 0)
            return;

        float w = dirty.Width;
        float h = dirty.Height;
        if (w <= 0 || h <= 0)
            return;

        double lonPerPx = VisibleRegion.LongitudeDegrees / w;
        double latPerPx = VisibleRegion.LatitudeDegrees / h;

        double centerLat = VisibleRegion.Center.Latitude;
        double centerLon = VisibleRegion.Center.Longitude;

        // Count nearby points for each location so we can colour by local density
        // Density threshold for "hot" colour: 5+ other points within 2x circle radius
        int[] density = ComputeDensity(w, h, lonPerPx, latPerPx, centerLat, centerLon);

        for (int i = 0; i < Points.Count; i++)
        {
            var p = Points[i];
            float sx = (float)(w / 2 + (p.Longitude - centerLon) / lonPerPx);
            float sy = (float)(h / 2 - (p.Latitude - centerLat) / latPerPx);

            // Skip points that are completely off screen
            if (sx < -CircleRadius || sx > w + CircleRadius ||
                sy < -CircleRadius || sy > h + CircleRadius)
                continue;

            // Colour: blue (sparse) → green → yellow → red (dense)
            Color colour = DensityColour(density[i]);
            canvas.FillColor = colour.WithAlpha(CircleAlpha / 255f);
            canvas.FillCircle(sx, sy, CircleRadius);
        }
    }

    // For each point, count how many other points fall within 2*CircleRadius pixels
    private int[] ComputeDensity(float w, float h,
        double lonPerPx, double latPerPx,
        double centerLat, double centerLon)
    {
        float[] xs = new float[Points.Count];
        float[] ys = new float[Points.Count];

        for (int i = 0; i < Points.Count; i++)
        {
            xs[i] = (float)(w / 2 + (Points[i].Longitude - centerLon) / lonPerPx);
            ys[i] = (float)(h / 2 - (Points[i].Latitude - centerLat) / latPerPx);
        }

        float threshold = CircleRadius * 2;
        int[] counts = new int[Points.Count];

        for (int i = 0; i < Points.Count; i++)
        {
            for (int j = i + 1; j < Points.Count; j++)
            {
                float dx = xs[i] - xs[j];
                float dy = ys[i] - ys[j];
                if (MathF.Sqrt(dx * dx + dy * dy) < threshold)
                {
                    counts[i]++;
                    counts[j]++;
                }
            }
        }

        return counts;
    }

    // Maps density count to a colour on the blue → red spectrum
    private static Color DensityColour(int count)
    {
        // Clamp to 0–10 range, then map linearly
        float t = Math.Clamp(count / 10f, 0f, 1f);

        // Lerp: blue (0,0,1) → cyan (0,1,1) → green (0,1,0) → yellow (1,1,0) → red (1,0,0)
        if (t < 0.25f)
        {
            float s = t / 0.25f;
            return Color.FromRgb(0, s, 1); // blue → cyan
        }
        else if (t < 0.5f)
        {
            float s = (t - 0.25f) / 0.25f;
            return Color.FromRgb(0, 1, 1 - s); // cyan → green
        }
        else if (t < 0.75f)
        {
            float s = (t - 0.5f) / 0.25f;
            return Color.FromRgb(s, 1, 0); // green → yellow
        }
        else
        {
            float s = (t - 0.75f) / 0.25f;
            return Color.FromRgb(1, 1 - s, 0); // yellow → red
        }
    }
}
