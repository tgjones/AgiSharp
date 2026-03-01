namespace AgiSharp;

public readonly struct DirectoryEntry
{
    private readonly string _rootDirectory;

    public readonly string Type;
    public readonly int Index;
    public readonly bool IsInvalid;
    public readonly byte VolumeNumber;
    public readonly int Position;

    public DirectoryEntry(string rootDirectory, string type, int index, bool isInvalid, byte volumeNumber, int position)
    {
        _rootDirectory = rootDirectory;
        Type = type;
        Index = index;
        IsInvalid = isInvalid;
        VolumeNumber = volumeNumber;
        Position = position;
    }

    public string Name => $"{Type}.{Index:D3}";

    public BinaryReader CreateReader()
    {
        var volFile = Path.Combine(_rootDirectory, $"VOL.{VolumeNumber}");

        var volFileReader = new BinaryReader(File.OpenRead(volFile));

        volFileReader.BaseStream.Seek(Position, SeekOrigin.Begin);

        return volFileReader;
    }
}
