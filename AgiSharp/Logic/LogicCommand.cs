namespace AgiSharp.Logic;

public unsafe struct LogicCommand
{
    public byte Opcode;
    public fixed byte Arguments[7];
}
