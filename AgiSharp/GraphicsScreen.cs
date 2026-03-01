namespace AgiSharp;

public sealed class GraphicsScreen
{
    public const ushort Width = 320;
    public const ushort Height = 200;

    public readonly byte DefaultColor;

    public readonly byte[] Pixels;

    public byte this[byte x, byte y]
    {
        get
        {
            var actualX = x * 2;

            if (actualX >= Width || y >= Height)
            {
                return DefaultColor;
            }

            return Pixels[(y * Width) + actualX];
        }
        set
        {
            var actualX = x * 2;

            if (actualX >= Width || y >= Height)
            {
                return;
            }

            Pixels[(y * Width) + actualX] = value;
            Pixels[(y * Width) + actualX + 1] = value;
        }
    }

    public GraphicsScreen(byte defaultColor)
    {
        DefaultColor = defaultColor;

        Pixels = new byte[Width * Height];

        Clear();
    }

    public void Clear()
    {
        Array.Fill(Pixels, DefaultColor);
    }
}
