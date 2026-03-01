namespace AgiSharp.View;

public sealed class ViewResource
{
    private readonly ResourceFileHeader _header;
    private readonly byte[] _data;

    private readonly ushort[] _loopOffsets;

    public readonly byte LoopCount;

    public ViewResource(BinaryReader reader)
    {
        _header = new ResourceFileHeader(reader);

        _data = reader.ReadBytes(_header.Length);

        using var dataReader = new BinaryReader(new MemoryStream(_data));

        dataReader.ReadByte(); // Unknown
        dataReader.ReadByte(); // Unknown

        LoopCount = dataReader.ReadByte();

        var descriptionOffset = dataReader.ReadUInt16();

        _loopOffsets = new ushort[LoopCount];
        for (var i = 0; i < LoopCount; i++)
        {
            _loopOffsets[i] = dataReader.ReadUInt16();
        }
    }

    public byte GetCelCount(byte loop)
    {
        var loopOffset = _loopOffsets[loop];
        return _data[loopOffset];
    }

    private ushort GetCelOffset(byte loop, byte cel)
    {
        var loopOffset = _loopOffsets[loop];

        var celOffset = BitConverter.ToUInt16(_data, loopOffset + 1 + (2 * cel));

        // Cel offset is relative to start of loop.
        return (ushort)(loopOffset + celOffset);
    }

    public (ushort width, ushort height) GetCelDimensions(byte loop, byte cel)
    {
        var celOffset = GetCelOffset(loop, cel);

        return ((ushort)(_data[celOffset] * 2), _data[celOffset + 1]);
    }

    public void Draw(byte loop, byte cel, byte[] celData)
    {
        var celOffset = GetCelOffset(loop, cel);

        var width = _data[celOffset];
        var actualWidth = width * 2;
        var height = _data[celOffset + 1];

        var transparencyAndMirroring = _data[celOffset + 2];
        var mirroring = (byte)(transparencyAndMirroring >> 4);
        var isMirrored = (mirroring >> 3) == 1;
        var notMirroredLoop = mirroring & 0b111;
        var transparentColor = (byte)(transparencyAndMirroring & 0b1111);

        var isActuallyMirrored = isMirrored && loop != notMirroredLoop;

        void SetPixel(byte x, byte y, byte color)
        {
            var actualX = x * 2;

            if (isActuallyMirrored)
            {
                actualX = actualWidth - actualX - 2;
            }

            celData[(y * actualWidth) + actualX] = color;
            celData[(y * actualWidth) + actualX + 1] = color;
        }

        var index = celOffset + 3;

        for (byte y = 0; y < height; y++)
        {
            byte x = 0;

            byte chunk;
            while ((chunk = _data[index++]) != 0)
            {
                var chunkCount = (byte)(chunk & 0b1111);
                var chunkColor = (byte)(chunk >> 4);

                for (var chunkIndex = 0; chunkIndex < chunkCount; chunkIndex++)
                {
                    SetPixel((byte)(x + chunkIndex), y, chunkColor);
                }

                x += chunkCount;
            }

            // Fill rest of line with transparent color.
            for (var currentX = x; currentX < width; currentX++)
            {
                SetPixel(currentX, y, transparentColor);
            }
        }
    }
}