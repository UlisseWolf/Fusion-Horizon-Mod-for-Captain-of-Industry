using System;
using FusionHorizon.Logic;

namespace FusionHorizon.Tests;

/// <summary>Repainting one paint of a texture or an icon (<see cref="BuildingPaint"/>).</summary>
internal static class BuildingPaintTests {

	private static readonly Rgb TARGET = new(0x46, 0x8C, 0x55);
	private const byte ALPHA = 77;

	/// <summary>A blue paint: hue 200 to 225, median saturation 0.25 and brightness 0.6.</summary>
	private static PaintProfile bluePaint(params Ellipse[] excluded) => new(
		hueMin: 200, hueMax: 225, saturationMin: 0.08, saturationFull: 0.16,
		medianSaturation: 0.25, medianValue: 0.6, excluded);

	public static void Register(TestRunner runner) {
		runner.Add("colours survive the conversion to HSV and back", roundTrip);
		runner.Add("paint of the median shade becomes the target colour", medianShade);
		runner.Add("darker and lighter paint stays darker and lighter", shadingKept);
		runner.Add("other colours and alpha are left alone", otherColours);
		runner.Add("a highlight is compressed, not scaled up to white", highlightCompressed);
		runner.Add("duller paint stays duller in proportion", saturationKept);
		runner.Add("the hue range has narrow soft edges on both sides", hueEdges);
		runner.Add("worn paint near the grey threshold is recognized in part", softEdge);
		runner.Add("a half recognized pixel is blended halfway", blendedPixel);
		runner.Add("an excluded area is not repainted", excludedArea);
		runner.Add("rows are counted from the bottom", rowsFromBottom);
		runner.Add("a wrong picture size is rejected", wrongSize);
	}

	private static byte[] repaintOne(Rgb color) {
		byte[] pixel = { color.R, color.G, color.B, ALPHA };
		BuildingPaint.Repaint(pixel, 1, 1, bluePaint(), TARGET);
		return pixel;
	}

	private static void near(int expected, int actual, string what) =>
		Assert.Equal(true, Math.Abs(expected - actual) <= 1, $"{what}: expected about {expected}, got {actual}");

	private static void roundTrip() {
		foreach (Rgb color in new[] { TARGET, new Rgb(200, 30, 40), new Rgb(20, 30, 240), new Rgb(90, 90, 90), new Rgb(250, 0, 240) }) {
			BuildingPaint.ToHsv(color, out double hue, out double saturation, out double value);
			Assert.Equal(color, BuildingPaint.FromHsv(hue, saturation, value), "colour");
		}
	}

	private static void medianShade() {
		byte[] painted = repaintOne(BuildingPaint.FromHsv(212, 0.25, 0.6));
		near(TARGET.R, painted[0], "red");
		near(TARGET.G, painted[1], "green");
		near(TARGET.B, painted[2], "blue");
	}

	private static void shadingKept() {
		byte dark = repaintOne(BuildingPaint.FromHsv(212, 0.25, 0.3))[1];
		byte light = repaintOne(BuildingPaint.FromHsv(212, 0.25, 0.8))[1];
		near(TARGET.G / 2, dark, "half as bright");
		Assert.Equal(true, light > TARGET.G && light < 255, "lighter, not flattened to white");
	}

	private static void highlightCompressed() {
		// From the median 0.6 to 1, brightness 0.8 is halfway: so is the result, from the target to 1.
		byte light = repaintOne(BuildingPaint.FromHsv(212, 0.25, 0.8))[1];
		near((TARGET.G + 255) / 2, light, "halfway to white");
	}

	private static void saturationKept() {
		byte[] painted = repaintOne(BuildingPaint.FromHsv(212, 0.2, 0.6));
		BuildingPaint.ToHsv(new Rgb(painted[0], painted[1], painted[2]), out _, out double saturation, out _);
		BuildingPaint.ToHsv(TARGET, out _, out double targetSaturation, out _);
		Assert.Equal(true, Math.Abs(saturation - targetSaturation * 0.2 / 0.25) < 0.01, "four fifths of the saturation");
	}

	private static void hueEdges() {
		PaintProfile paint = bluePaint();
		foreach (double inside in new[] { 200.0, 212, 225 }) {
			Assert.Equal(1.0, paint.Weight(inside, 0.25), $"hue {inside}");
		}
		foreach (double outside in new[] { 196.9, 228.1, 20, 340 }) {
			Assert.Equal(0.0, paint.Weight(outside, 0.25), $"hue {outside}");
		}
		foreach (double edge in new[] { 198.5, 226.5 }) {
			Assert.Equal(true, Math.Abs(paint.Weight(edge, 0.25) - 0.5) < 1e-9, $"hue {edge} is halfway");
		}
	}

	private static void blendedPixel() {
		// Weight 0.5 through the grey threshold: halfway between the old pixel and the full repaint.
		var halfPaint = new PaintProfile(200, 225, 0.15, 0.35, medianSaturation: 0.25, medianValue: 0.6);
		Rgb blue = BuildingPaint.FromHsv(212, 0.25, 0.6);
		byte[] pixel = { blue.R, blue.G, blue.B, ALPHA };
		BuildingPaint.Repaint(pixel, 1, 1, halfPaint, TARGET);
		Assert.Equal(true, Math.Abs((blue.B + TARGET.B) / 2 - pixel[2]) <= 2, $"blue halfway, got {pixel[2]}");
	}

	private static void otherColours() {
		foreach (Rgb color in new[] { new Rgb(150, 150, 152), new Rgb(170, 100, 70), new Rgb(180, 150, 40) }) {
			byte[] pixel = repaintOne(color);
			Assert.Equal(color, new Rgb(pixel[0], pixel[1], pixel[2]), "colour");
		}
		Assert.Equal(ALPHA, repaintOne(BuildingPaint.FromHsv(212, 0.25, 0.6))[3], "alpha of paint");
	}

	private static void softEdge() {
		Assert.Equal(0.0, bluePaint().Weight(212, 0.08), "grey");
		Assert.Equal(true, Math.Abs(bluePaint().Weight(212, 0.12) - 0.5) < 1e-9, "halfway");
		Assert.Equal(1.0, bluePaint().Weight(212, 0.3), "paint");
	}

	/// <summary>Two pixels of paint, one of them under an excluded ellipse.</summary>
	private static bool[] repainted(int width, int height, Ellipse excluded) {
		Rgb blue = BuildingPaint.FromHsv(212, 0.25, 0.6);
		byte[] pixels = { blue.R, blue.G, blue.B, ALPHA, blue.R, blue.G, blue.B, ALPHA };
		BuildingPaint.Repaint(pixels, width, height, bluePaint(excluded), TARGET);
		return new[] { pixels[0] != blue.R, pixels[4] != blue.R };
	}

	private static void excludedArea() {
		bool[] changed = repainted(2, 1, new Ellipse(x: 0.75, y: 0.5, radiusX: 0.2, radiusY: 0.2));
		Assert.Equal(true, changed[0], "left pixel repainted");
		Assert.Equal(false, changed[1], "right pixel repainted");
	}

	private static void rowsFromBottom() {
		bool[] changed = repainted(1, 2, new Ellipse(x: 0.5, y: 0.25, radiusX: 0.2, radiusY: 0.2));
		Assert.Equal(false, changed[0], "first row, at the bottom, repainted");
		Assert.Equal(true, changed[1], "second row, at the top, repainted");
	}

	private static void wrongSize() {
		try {
			BuildingPaint.Repaint(new byte[8], 3, 1, bluePaint(), TARGET);
		} catch (ArgumentException) {
			return;
		}
		throw new Exception("no exception");
	}
}
