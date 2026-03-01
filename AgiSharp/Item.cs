namespace AgiSharp;

public ref struct Item
{
    public readonly ReadOnlySpan<byte> Name;
    public ref byte RoomNumber;

    public Item(ReadOnlySpan<byte> name, ref byte roomNumber)
    {
        Name = name;
        RoomNumber = ref roomNumber;
    }
}
