namespace AgiSharp;

public sealed class Directory
{
    public readonly DirectoryEntry[] LogicEntries;
    public readonly DirectoryEntry[] PictureEntries;
    public readonly DirectoryEntry[] SoundEntries;
    public readonly DirectoryEntry[] ViewEntries;

    public Directory(string rootDirectory)
    {
        LogicEntries = ReadEntries(rootDirectory, "LOGDIR", "LOGIC");
        PictureEntries = ReadEntries(rootDirectory, "PICDIR", "PICTURE");
        SoundEntries = ReadEntries(rootDirectory, "SNDDIR", "SOUND");
        ViewEntries = ReadEntries(rootDirectory, "VIEWDIR", "VIEW");
    }

    private static DirectoryEntry[] ReadEntries(string rootDirectory, string name, string type)
    {
        using var stream = File.OpenRead(Path.Combine(rootDirectory, name));
        using var reader = new BinaryReader(stream);

        var result = new DirectoryEntry[stream.Length / 3];

        for (var i = 0; i < result.Length; i++)
        {
            var byte1 = reader.ReadByte();
            var byte2 = reader.ReadByte();
            var byte3 = reader.ReadByte();

            var isInvalid = byte1 == 0xFF && byte2 == 0xFF && byte3 == 0xFF;

            var volumeNumber = (byte)(byte1 >> 4);
            var position = ((byte1 & 0xF) << 16) | (byte2 << 8) | byte3;

            result[i] = new DirectoryEntry(rootDirectory, type, i, isInvalid, volumeNumber, position);
        }

        return result;
    }
}
