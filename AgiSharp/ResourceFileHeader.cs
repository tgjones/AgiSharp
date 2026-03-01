namespace AgiSharp;

public readonly struct ResourceFileHeader
{
    public readonly ushort Signature;
    public readonly byte VolumeNumber;
    public readonly ushort Length;

    public ResourceFileHeader(BinaryReader reader)
    {
        Signature = reader.ReadUInt16();
        VolumeNumber = reader.ReadByte();
        Length = reader.ReadUInt16();
    }
}
