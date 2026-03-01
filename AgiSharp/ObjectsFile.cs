namespace AgiSharp;

public sealed class ObjectsFile
{
    private readonly byte[] _data;

    public readonly byte MaxAnimatedObjects;

    public ObjectsFile(string gameDirectory)
    {
        _data = File.ReadAllBytes(Path.Combine(gameDirectory, "OBJECT"));

        DecryptData();

        using var stream = new MemoryStream(_data);
        using var reader = new BinaryReader(stream);

        var itemNamesOffset = reader.ReadUInt16();
        MaxAnimatedObjects = reader.ReadByte();
    }

    private void DecryptData()
    {
        const string decryptionKey = "Avis Durgan";

        var decryptionIndex = 0;

        for (var i = 0; i < _data.Length; i++)
        {
            _data[i] ^= (byte)decryptionKey[decryptionIndex];

            decryptionIndex++;
            if (decryptionIndex >= decryptionKey.Length)
            {
                decryptionIndex = 0;
            }
        }
    }

    public Item GetItem(int number)
    {
        const int item0Offset = 3;
        var itemOffset = item0Offset + (3 * (number - 1));

        var nameOffset = BitConverter.ToUInt16(_data, itemOffset);
        ref var roomNumber = ref _data[itemOffset + 2];

        var namePointer = item0Offset + nameOffset;

        var pointerTemp = namePointer;

        var nameLength = 0;
        while (_data[pointerTemp] != 0)
        {
            pointerTemp++;
            nameLength++;
        }

        return new Item(
            new ReadOnlySpan<byte>(_data, namePointer, nameLength),
            ref roomNumber);
    }
}
