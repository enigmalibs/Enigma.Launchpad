using System;
using System.Buffers.Binary;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using Avalonia;
using Avalonia.Media.Imaging;
using Enigma.Launchpad.Desktop.Services;

namespace Enigma.Launchpad.Desktop.UnitTests.Infrastructure;

/// <summary>
/// Real image files, made and read with Avalonia: call them on the headless UI thread.
/// </summary>
internal static class TestImages
{
    /// <summary>
    /// A PNG file of one colour, as a site would serve it.
    /// </summary>
    public static byte[] Png(int width, int height) => Save(width, height, PngBitmapEncoderOptions.Default);

    /// <summary>
    /// A JPEG file of one colour.
    /// </summary>
    public static byte[] Jpeg(int width, int height) => Save(width, height, JpegBitmapEncoderOptions.Default);

    /// <summary>
    /// An ICO file holding one square PNG image, the way modern icons are made.
    /// </summary>
    public static byte[] Ico(int size)
    {
        byte[] png = Png(size, size);
        byte[] ico = new byte[6 + 16 + png.Length];

        BinaryPrimitives.WriteUInt16LittleEndian(ico.AsSpan(2), 1);                   // an icon, not a cursor
        BinaryPrimitives.WriteUInt16LittleEndian(ico.AsSpan(4), 1);                   // one image
        ico[6] = (byte)(size % 256);                                                   // 0 stands for 256
        ico[7] = (byte)(size % 256);
        BinaryPrimitives.WriteUInt16LittleEndian(ico.AsSpan(10), 1);                  // planes
        BinaryPrimitives.WriteUInt16LittleEndian(ico.AsSpan(12), 32);                 // bits per pixel
        BinaryPrimitives.WriteUInt32LittleEndian(ico.AsSpan(14), (uint)png.Length);
        BinaryPrimitives.WriteUInt32LittleEndian(ico.AsSpan(18), 22);                 // where the image starts
        png.CopyTo(ico, 22);

        return ico;
    }

    /// <summary>
    /// A PNG file of a few kilobytes that says it is this large, whatever memory its pixels would take.
    /// </summary>
    public static byte[] BlankPng(int width, int height)
    {
        using MemoryStream file = new();
        file.Write([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);

        // One bit per pixel, grey, no interlacing.
        byte[] header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        header[8] = 1;
        WriteChunk(file, "IHDR", header);

        using MemoryStream rows = new();

        using (ZLibStream packed = new(rows, CompressionLevel.SmallestSize, leaveOpen: true))
        {
            byte[] row = new byte[1 + ((width + 7) / 8)];

            for (int y = 0; y < height; y++)
            {
                packed.Write(row);
            }
        }

        WriteChunk(file, "IDAT", rows.ToArray());
        WriteChunk(file, "IEND", []);
        return file.ToArray();
    }

    /// <summary>
    /// The size of an image file.
    /// </summary>
    public static PixelSize SizeOf(byte[] image)
    {
        using MemoryStream file = new(image, writable: false);
        using Bitmap bitmap = new(file);
        return bitmap.PixelSize;
    }

    private static void WriteChunk(Stream file, string type, byte[] data)
    {
        byte[] number = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(number, data.Length);
        file.Write(number);

        byte[] body = [.. Encoding.ASCII.GetBytes(type), .. data];
        file.Write(body);

        uint crc = 0xFFFFFFFF;

        foreach (byte value in body)
        {
            crc ^= value;

            for (int bit = 0; bit < 8; bit++)
            {
                crc = (crc & 1) == 0 ? crc >> 1 : (crc >> 1) ^ 0xEDB88320;
            }
        }

        BinaryPrimitives.WriteUInt32BigEndian(number, ~crc);
        file.Write(number);
    }

    private static byte[] Save(int width, int height, BitmapEncoderOptions options)
    {
        byte[] bgra = Enumerable.Repeat<byte>(0xC0, width * height * 4).ToArray();
        using Bitmap bitmap = ProgramIcons.ToBitmap(new ProgramIconPixels(width, height, bgra));
        using MemoryStream file = new();
        bitmap.Save(file, options);
        return file.ToArray();
    }
}
