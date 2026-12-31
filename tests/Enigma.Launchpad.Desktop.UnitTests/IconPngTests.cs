using System;
using System.IO;
using Avalonia;
using Avalonia.Media.Imaging;
using Enigma.Launchpad.Core.Shortcuts;
using Enigma.Launchpad.Desktop.Services;
using Enigma.Launchpad.Desktop.UnitTests.Infrastructure;
using Xunit;

namespace Enigma.Launchpad.Desktop.UnitTests;

[Collection(HeadlessCollection.Name)]
public sealed class IconPngTests(HeadlessAvaloniaFixture fixture)
{
    private static ReadOnlySpan<byte> PngSignature => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    [Fact]
    public void ASmallImage_KeepsItsSize()
        => fixture.Run(() =>
        {
            using Bitmap icon = IconPng.Decode(TestImages.Png(16, 16));

            Assert.Equal(new PixelSize(16, 16), icon.PixelSize);
        });

    [Fact]
    public void ALargerImage_IsScaledDownToFit_KeepingItsShape()
        => fixture.Run(() =>
        {
            using Bitmap icon = IconPng.Decode(TestImages.Png(256, 128));

            Assert.Equal(new PixelSize(IconPng.MaxSize, IconPng.MaxSize / 2), icon.PixelSize);
        });

    [Fact]
    public void Normalize_GivesAPngNoLargerThanTheMaximum()
        => fixture.Run(() =>
        {
            byte[] png = IconPng.Normalize(TestImages.Png(100, 100));

            Assert.True(png.AsSpan().StartsWith(PngSignature));
            Assert.Equal(new PixelSize(IconPng.MaxSize, IconPng.MaxSize), TestImages.SizeOf(png));
        });

    [Fact]
    public void AnImageWithTooManyPixels_IsRefused_HoweverSmallItsFile()
        => fixture.Run(() =>
        {
            byte[] png = TestImages.BlankPng(16_000, 16_000);
            Assert.True(png.Length < ShortcutIcon.MaxBytes);

            InvalidDataException refusal = Assert.Throws<InvalidDataException>(() => IconPng.Decode(png));
            Assert.Contains("4 million pixels", refusal.Message, StringComparison.Ordinal);
            Assert.Throws<InvalidDataException>(() => IconPng.Normalize(png, IconPng.MaxPickedPixels));
        });

    [Fact]
    public void TheLimit_IsTheNumberOfPixels_NotTheLongestSide()
        => fixture.Run(() =>
        {
            using Bitmap atTheLimit = IconPng.Decode(TestImages.BlankPng(2048, 2048));
            using Bitmap wide = IconPng.Decode(TestImages.BlankPng(8192, 512));

            Assert.Equal(new PixelSize(48, 48), atTheLimit.PixelSize);
            Assert.Equal(new PixelSize(48, 3), wide.PixelSize);
            Assert.Throws<InvalidDataException>(() => IconPng.Decode(TestImages.BlankPng(2048, 2049)));
        });

    [Fact]
    public void APickedPhoto_MayHaveMorePixels()
        => fixture.Run(() =>
        {
            byte[] photo = TestImages.BlankPng(6000, 4000);

            Assert.Equal(new PixelSize(48, 32), TestImages.SizeOf(IconPng.Normalize(photo, IconPng.MaxPickedPixels)));
            Assert.Throws<InvalidDataException>(() => IconPng.Normalize(photo));
        });

    [Theory]
    [InlineData("png")]
    [InlineData("jpeg")]
    [InlineData("ico")]
    [InlineData("gif")]
    [InlineData("bmp")]
    [InlineData("webp")]
    public void EveryFormatOfThePicker_IsRead(string format)
        => fixture.Run(() =>
        {
            byte[] file = format switch
            {
                "png" => TestImages.Png(32, 32),
                "jpeg" => TestImages.Jpeg(32, 32),
                "ico" => TestImages.Ico(32),
                "gif" => Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAP///yH5BAEAAAAALAAAAAABAAEAAAIBRAA7"),
                "bmp" => Convert.FromBase64String("Qk06AAAAAAAAADYAAAAoAAAAAQAAAAEAAAABABgAAAAAAAQAAAATCwAAEwsAAAAAAAAAAAAA////AA=="),
                _ => Convert.FromBase64String("UklGRhoAAABXRUJQVlA4TA0AAAAvAAAAEAcQERGIiP4HAA=="),
            };

            using Bitmap icon = IconPng.Decode(file);

            Assert.InRange(icon.PixelSize.Width, 1, 32);
        });

    [Fact]
    public void BytesThatAreNoImage_AreRefused()
        => fixture.Run(() => Assert.ThrowsAny<Exception>(() => IconPng.Decode(ImageBytes.Png(1, 2, 3))));
}
