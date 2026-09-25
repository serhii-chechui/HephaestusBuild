using System.IO;
using UnityEngine;

namespace WTFGames.Hephaestus.BuildSystem.Editor
{
    /// <summary>
    /// Re-encodes the app-icon PNGs of an Xcode project as opaque RGB. App Store Connect rejects icons with an
    /// alpha channel, and Unity carries the alpha of the source icon into the asset catalog.
    /// </summary>
    public static class AppIconFlattener
    {
        /// <summary>
        /// Flattens every PNG in the *.appiconset folders under the Xcode project and returns how many were written.
        /// </summary>
        public static int Flatten(string pathToBuiltProject, Color backgroundColor)
        {
            var searchRoot = Path.Combine(pathToBuiltProject, "Unity-iPhone");
            if (!Directory.Exists(searchRoot))
            {
                searchRoot = pathToBuiltProject;
            }

            var processed = 0;
            foreach (var iconSet in Directory.GetDirectories(searchRoot, "*.appiconset", SearchOption.AllDirectories))
            {
                foreach (var png in Directory.GetFiles(iconSet, "*.png", SearchOption.TopDirectoryOnly))
                {
                    if (FlattenPng(png, backgroundColor))
                    {
                        processed++;
                    }
                }
            }

            Debug.Log(processed > 0
                ? $"✅ App icons re-encoded without alpha: {processed} file(s)"
                : "ℹ️ No app-icon PNGs found to flatten");
            return processed;
        }

        /// <summary>
        /// Composites transparent pixels over <paramref name="backgroundColor"/> and writes the file back as an
        /// RGB24 PNG. Returns false when the file could not be decoded.
        /// </summary>
        public static bool FlattenPng(string path, Color backgroundColor)
        {
            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!source.LoadImage(File.ReadAllBytes(path)))
            {
                Object.DestroyImmediate(source);
                return false;
            }

            var pixels = source.GetPixels();
            for (var i = 0; i < pixels.Length; i++)
            {
                var a = pixels[i].a;
                if (a >= 1f)
                {
                    continue;
                }

                // Straight-alpha composite over the background, then force opaque.
                pixels[i] = new Color(
                    pixels[i].r * a + backgroundColor.r * (1f - a),
                    pixels[i].g * a + backgroundColor.g * (1f - a),
                    pixels[i].b * a + backgroundColor.b * (1f - a),
                    1f);
            }

            var opaque = new Texture2D(source.width, source.height, TextureFormat.RGB24, false);
            opaque.SetPixels(pixels);
            opaque.Apply(false);
            File.WriteAllBytes(path, opaque.EncodeToPNG());

            Object.DestroyImmediate(source);
            Object.DestroyImmediate(opaque);
            return true;
        }
    }
}
