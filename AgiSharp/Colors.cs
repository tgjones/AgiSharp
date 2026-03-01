namespace AgiSharp;

public readonly record struct RgbColor(byte R, byte G, byte B)
{
    public uint ToUint32()
    {
        const byte a = 255;
        return unchecked(((uint)(a << 24)) | ((uint)R << 16) | ((uint)G << 8) | B);
    }
}

public static class Colors
{
    public static readonly RgbColor[] Palette =
    {
        new RgbColor(0x00, 0x00, 0x00), // black
        new RgbColor(0x00, 0x00, 0xAA), // blue
        new RgbColor(0x00, 0xAA, 0x00), // green
        new RgbColor(0x00, 0xAA, 0xAA), // cyan
        new RgbColor(0xAA, 0x00, 0x00), // red
        new RgbColor(0xAA, 0x00, 0xAA), // magenta
        new RgbColor(0xAA, 0x55, 0x00), // brown
        new RgbColor(0xAA, 0xAA, 0xAA), // light grey
        new RgbColor(0x55, 0x55, 0x55), // dark grey
        new RgbColor(0x55, 0x55, 0xFF), // light blue
        new RgbColor(0x55, 0xFF, 0x55), // light green
        new RgbColor(0x55, 0xFF, 0xFF), // light cyan
        new RgbColor(0xFF, 0x55, 0x55), // light red
        new RgbColor(0xFF, 0x55, 0xFF), // light magenta
        new RgbColor(0xFF, 0xFF, 0x55), // yellow
        new RgbColor(0xFF, 0xFF, 0xFF), // white
    };
}
