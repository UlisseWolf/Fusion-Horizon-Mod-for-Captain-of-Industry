using FusionHorizon.Logic;
using UnityEngine;

namespace FusionHorizon.Visuals;

/// <summary>
/// Makes a repainted copy of a texture the game loaded. The game's textures cannot be read from code,
/// so the texture is drawn into a temporary render texture and read back from there. Both are sRGB,
/// so the stored colour values do not change. Uses only public Unity API, on Unity's main thread.
/// The technique is the one of Geology &amp; Reservoir Engineering (<c>Visuals/TexturePixels</c>).
/// </summary>
internal static class TextureRepainter {

	public static Texture2D Repaint(Texture source, PaintProfile paint, Rgb color, string name) {
		byte[] pixels = read(source);
		BuildingPaint.Repaint(pixels, source.width, source.height, paint, color);

		// With mipmaps, like the originals: models and icons are drawn well below their full size.
		var result = new Texture2D(source.width, source.height, TextureFormat.RGBA32, mipChain: true, linear: false) {
			name = name,
			wrapMode = source.wrapMode,
			filterMode = source.filterMode,
			anisoLevel = source.anisoLevel,
		};
		result.SetPixelData(pixels, mipLevel: 0);
		result.Apply(updateMipmaps: true, makeNoLongerReadable: true);
		return result;
	}

	private static byte[] read(Texture source) {
		RenderTexture target = RenderTexture.GetTemporary(
			source.width, source.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
		RenderTexture previous = RenderTexture.active;
		var readable = new Texture2D(source.width, source.height, TextureFormat.RGBA32, mipChain: false, linear: false);
		try {
			Graphics.Blit(source, target);
			RenderTexture.active = target;
			readable.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0, recalculateMipMaps: false);
			return readable.GetRawTextureData();
		} finally {
			RenderTexture.active = previous;
			RenderTexture.ReleaseTemporary(target);
			Object.Destroy(readable);
		}
	}
}
