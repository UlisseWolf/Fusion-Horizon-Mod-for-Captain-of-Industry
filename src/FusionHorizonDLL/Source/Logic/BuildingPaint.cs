using System;

namespace FusionHorizon.Logic;

/// <summary>
/// Changes the colour of one paint in a picture, on plain pixels so that it can be tested without
/// the game. <c>Visuals/BuildingPainter</c> uses it on the texture of the reactor models and
/// <c>Visuals/BuildingIcons</c> on their toolbar icons. The method is the one of Geology &amp;
/// Reservoir Engineering (<c>Logic/MachinePaint</c>), by the same author.
///
/// Pixels are RGBA bytes, four per pixel, rows from the bottom up (Unity's order), with the sRGB
/// values stored in the texture.
/// </summary>
internal static class BuildingPaint {

	private const int BYTES_PER_PIXEL = 4;

	/// <summary>Width of the soft edge on each side of a paint's hue range, in degrees.</summary>
	public const double HUE_FEATHER = 3;

	/// <summary>
	/// Repaints, in place, the pixels that belong to <paramref name="paint"/>. A pixel of the paint's
	/// median shade becomes exactly <paramref name="target"/>; lighter and darker ones keep their
	/// shading around it. Every other colour, and alpha, stay as they are.
	/// </summary>
	public static void Repaint(byte[] rgba, int width, int height, PaintProfile paint, Rgb target) {
		if (width <= 0 || height <= 0 || rgba.Length != width * height * BYTES_PER_PIXEL) {
			throw new ArgumentException($"expected {width} x {height} pixels", nameof(rgba));
		}

		ToHsv(target, out double targetHue, out double targetSaturation, out double targetValue);
		for (int i = 0; i < rgba.Length; i += BYTES_PER_PIXEL) {
			var pixel = new Rgb(rgba[i], rgba[i + 1], rgba[i + 2]);
			ToHsv(pixel, out double hue, out double saturation, out double value);
			double weight = paint.Weight(hue, saturation);
			if (weight <= 0) {
				continue;
			}
			int index = i / BYTES_PER_PIXEL;
			if (paint.Excludes((index % width + 0.5) / width, (index / width + 0.5) / height)) {
				continue;
			}

			Rgb painted = FromHsv(
				targetHue,
				Math.Min(1, targetSaturation * saturation / paint.MedianSaturation),
				moveMedian(value, paint.MedianValue, targetValue));
			rgba[i] = blend(pixel.R, painted.R, weight);
			rgba[i + 1] = blend(pixel.G, painted.G, weight);
			rgba[i + 2] = blend(pixel.B, painted.B, weight);
		}
	}

	/// <summary>
	/// Moves a brightness so that <paramref name="median"/> lands on <paramref name="target"/> while 0
	/// stays 0 and 1 stays 1, so that a bright target does not flatten the highlights.
	/// </summary>
	private static double moveMedian(double value, double median, double target) =>
		value <= median
			? target * value / median
			: target + (1 - target) * (value - median) / (1 - median);

	private static byte blend(byte from, byte to, double weight) =>
		(byte)Math.Round(from + (to - from) * weight);

	/// <summary>Hue in degrees (0 to 360), saturation and value (0 to 1).</summary>
	internal static void ToHsv(Rgb color, out double hue, out double saturation, out double value) {
		int max = Math.Max(color.R, Math.Max(color.G, color.B));
		int min = Math.Min(color.R, Math.Min(color.G, color.B));
		double delta = max - min;
		value = max / 255.0;
		saturation = max == 0 ? 0 : delta / max;
		if (max == min) {
			hue = 0;
		} else if (max == color.R) {
			hue = 60 * ((color.G - color.B) / delta);
		} else if (max == color.G) {
			hue = 60 * ((color.B - color.R) / delta + 2);
		} else {
			hue = 60 * ((color.R - color.G) / delta + 4);
		}
		if (hue < 0) {
			hue += 360;
		}
	}

	internal static Rgb FromHsv(double hue, double saturation, double value) {
		return new Rgb(channel(5), channel(3), channel(1));

		// The standard closed form: each channel is the same wave, shifted along the hue circle.
		byte channel(double shift) {
			double k = (shift + hue / 60) % 6;
			double wave = Math.Max(0, Math.Min(1, Math.Min(k, 4 - k)));
			return (byte)Math.Round(255 * value * (1 - saturation * wave));
		}
	}
}

/// <summary>A colour, 0 to 255 per channel.</summary>
internal readonly struct Rgb {

	public readonly byte R, G, B;

	public Rgb(byte r, byte g, byte b) {
		R = r;
		G = g;
		B = b;
	}
}

/// <summary>
/// An ellipse of a picture that is never repainted, in fractions of its width and height from the
/// bottom-left corner.
/// </summary>
internal readonly struct Ellipse {

	private readonly double m_x, m_y, m_radiusX, m_radiusY;

	public Ellipse(double x, double y, double radiusX, double radiusY) {
		m_x = x;
		m_y = y;
		m_radiusX = radiusX;
		m_radiusY = radiusY;
	}

	public bool Contains(double x, double y) {
		double dx = (x - m_x) / m_radiusX;
		double dy = (y - m_y) / m_radiusY;
		return dx * dx + dy * dy <= 1;
	}
}

/// <summary>What one paint looks like in one picture: how to recognize it, and its median shade.</summary>
internal sealed class PaintProfile {

	/// <summary>The median shade, which becomes exactly the target colour.</summary>
	public readonly double MedianSaturation, MedianValue;

	private readonly double m_hueMin, m_hueMax, m_saturationMin, m_saturationFull;
	private readonly Ellipse[] m_excluded;

	/// <param name="hueMin">Lowest hue of the paint, in degrees.</param>
	/// <param name="hueMax">Highest hue of the paint, in degrees.</param>
	/// <param name="saturationMin">Up to this saturation a pixel is concrete or metal, not paint.</param>
	/// <param name="saturationFull">From this saturation up, a pixel is fully paint.</param>
	/// <param name="excluded">Areas with other parts of the same colour, such as glass.</param>
	public PaintProfile(
			double hueMin, double hueMax, double saturationMin, double saturationFull,
			double medianSaturation, double medianValue, params Ellipse[] excluded) {
		m_hueMin = hueMin;
		m_hueMax = hueMax;
		m_saturationMin = saturationMin;
		m_saturationFull = saturationFull;
		MedianSaturation = medianSaturation;
		MedianValue = medianValue;
		m_excluded = excluded;
	}

	/// <summary>How much a colour belongs to the paint: 1 inside its range, 0 outside, soft in between.</summary>
	public double Weight(double hue, double saturation) =>
		ramp(m_saturationMin, m_saturationFull, saturation)
		* ramp(m_hueMin - BuildingPaint.HUE_FEATHER, m_hueMin, hue)
		* (1 - ramp(m_hueMax, m_hueMax + BuildingPaint.HUE_FEATHER, hue));

	public bool Excludes(double x, double y) {
		foreach (Ellipse area in m_excluded) {
			if (area.Contains(x, y)) {
				return true;
			}
		}
		return false;
	}

	private static double ramp(double from, double to, double x) =>
		Math.Max(0, Math.Min(1, (x - from) / (to - from)));
}
