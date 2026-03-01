namespace AgiSharp.Logic;

public readonly struct LogicResourceHeader
{
    public readonly ushort Signature;
    public readonly byte VolumeNumber;
    public readonly ushort Length;
    public readonly ushort OffsetToText;

    public LogicResourceHeader(BinaryReader reader)
    {
        Signature = reader.ReadUInt16();
        VolumeNumber = reader.ReadByte();
        Length = reader.ReadUInt16();
        OffsetToText = reader.ReadUInt16();
    }
}
