using System;
using System.IO;
using Avalonia;
using Avalonia.Media.Imaging;
using SkiaSharp;

namespace Enigma.Launchpad.Desktop.Services;

/// <summary>
/// Turns icon images into the small PNG files the launchpad keeps with its shortcuts, and back.
/// </summary>
/// <remarks>
/// Every icon — a program's, a website's, a file the user picked — goes through here, so a stored icon is always a
/// PNG no larger than <see cref="MaxSize"/>: sharp on a 24 px tile up to 200 % scaling, and a few kilobytes of JSON.
/// A file says little about the memory its image takes — a plain image of 16,000 pixels a side is a small file — so its
/// dimensions are read from its header, and too many pixels are refused before any is decoded.
/// </remarks>
internal static class IconPng
{
    /// <summary>
    /// The largest width or height an icon is kept at, in pixels: twice the tile's 24.
    /// </summary>
    internal const int MaxSize = 48;

    /// <summary>
    /// The most pixels decoded for an icon nobody chose: a website's, or one kept with a shortcut, which an imported
    /// file can bring. 2,048 a side, 16 MB once decoded.
    /// </summary>
    internal const int MaxPixels = 2048 * 2048;

    /// <summary>
    /// The most pixels decoded for an image file the user picked: enough for a photo, 160 MB once decoded.
    /// </summary>
    internal const int MaxPickedPixels = 40_000_000;

    /// <summary>
    /// Decodes an image file — PNG, ICO, GIF, JPEG, WebP or BMP — scaled down to fit <see cref="MaxSize"/> when it
    /// is larger.
    /// </summary>
    /// <param name="bytes">The file's bytes.</param>
    /// <param name="maxPixels">The most pixels the image may have, all decoded at once.</param>
    /// <returns>The image.</returns>
    /// <exception cref="InvalidDataException">The bytes are not an image, or it has too many pixels.</exception>
    /// <exception cref="Exception">The image is damaged; which exception depends on the decoder.</exception>
    internal static Bitmap Decode(byte[] bytes, int maxPixels = MaxPixels)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        RefuseTooManyPixels(bytes, maxPixels);

        using MemoryStream stream = new(bytes, writable: false);
        Bitmap decoded = new(stream);
        PixelSize size = decoded.PixelSize;

        if ((size.Width <= MaxSize) && (size.Height <= MaxSize))
        {
            return decoded;
        }

        using (decoded)
        {
            double scale = (double)MaxSize / Math.Max(size.Width, size.Height);
            PixelSize scaled = new(
                Math.Max(1, (int)Math.Round(size.Width * scale)),
                Math.Max(1, (int)Math.Round(size.Height * scale)));

            return decoded.CreateScaledBitmap(scaled, BitmapInterpolationMode.HighQuality);
        }
    }

    /// <summary>
    /// Writes an image as a PNG file.
    /// </summary>
    /// <param name="bitmap">The image.</param>
    /// <returns>The file's bytes.</returns>
    internal static byte[] Encode(Bitmap bitmap)
    {
        ArgumentNullException.ThrowIfNull(bitmap);

        using MemoryStream file = new();
        bitmap.Save(file, PngBitmapEncoderOptions.Default);
        return file.ToArray();
    }

    /// <summary>
    /// Re-encodes an image file as a PNG no larger than <see cref="MaxSize"/>.
    /// </summary>
    /// <param name="bytes">The file's bytes.</param>
    /// <param name="maxPixels">The most pixels the image may have.</param>
    /// <returns>The PNG file's bytes.</returns>
    /// <exception cref="InvalidDataException">The bytes are not an image, or it has too many pixels.</exception>
    /// <exception cref="Exception">The image is damaged; which exception depends on the decoder.</exception>
    internal static byte[] Normalize(byte[] bytes, int maxPixels = MaxPixels)
    {
        using Bitmap bitmap = Decode(bytes, maxPixels);
        return Encode(bitmap);
    }

    /// <summary>
    /// Reads the image's dimensions from its header, with the decoder Avalonia draws with, and refuses too many pixels.
    /// </summary>
    private static void RefuseTooManyPixels(byte[] bytes, int maxPixels)
    {
        using SKData data = SKData.CreateCopy(bytes);
        using SKCodec codec = SKCodec.Create(data) ?? throw new InvalidDataException("This file is not an image the launchpad can show.");

        if ((long)codec.Info.Width * codec.Info.Height > maxPixels)
        {
            throw new InvalidDataException($"This image has more than {maxPixels / 1_000_000} million pixels, too many for an icon.");
        }
    }
}
