using System.Text;

namespace AgiSharp.Logic;

public sealed class LogicResource
{
    public readonly LogicResourceHeader Header;

    private readonly int _messageCount;
    private readonly int _messagePointersBase;
    private readonly int _messagePointersOffset;
    private readonly int _messageDataOffset;

    public readonly byte[] Data;

    public LogicResource(BinaryReader reader)
    {
        Header = new LogicResourceHeader(reader);

        Data = reader.ReadBytes(Header.Length);

        _messageCount = Data[Header.OffsetToText];
        _messagePointersBase = Header.OffsetToText + 1;
        _messagePointersOffset = Header.OffsetToText + 3;
        _messageDataOffset = _messagePointersOffset + _messageCount * 2;

        DecryptMessages();
    }

    private void DecryptMessages()
    {
        const string decryptionKey = "Avis Durgan";

        var decryptionIndex = 0;

        for (var i = _messageDataOffset; i < Data.Length; i++)
        {
            Data[i] ^= (byte)decryptionKey[decryptionIndex];

            decryptionIndex++;
            if (decryptionIndex >= decryptionKey.Length)
            {
                decryptionIndex = 0;
            }
        }
    }

    private ReadOnlySpan<byte> GetMessageSpan(int number)
    {
        var messagePointerPointer = _messagePointersOffset + ((number - 1) * 2);
        var messagePointer = _messagePointersBase + BitConverter.ToUInt16(Data, messagePointerPointer);

        var pointerTemp = messagePointer;

        var messageLength = 0;
        while (Data[pointerTemp] != 0)
        {
            pointerTemp++;
            messageLength++;
        }

        return new ReadOnlySpan<byte>(Data, messagePointer, messageLength);
    }

    public string GetMessageString(int number) => Encoding.ASCII.GetString(GetMessageSpan(number));

    public unsafe string Disassemble(WordTokensFile wordTokens, ObjectsFile objects)
    {
        var sb = new StringBuilder();

        var indentLevel = 0;

        void WriteIndent()
        {
            sb.Append(new string(' ', indentLevel * 4));
        }

        var parseConditions = false;
        var negateNextCondition = false;
        var isFirstCondition = false;
        var inOrBlock = false;

        var ifBlockEndPositions = new Stack<long>();

        var labels = DiscoverLabels();

        var reader = new BinaryReader(new MemoryStream(Data));
        var endPosition = Header.OffsetToText;

        while (reader.BaseStream.Position < endPosition)
        {
            while (ifBlockEndPositions.Count > 0 && ifBlockEndPositions.Peek() == reader.BaseStream.Position)
            {
                indentLevel--;
                WriteIndent();
                sb.AppendLine("}");
                ifBlockEndPositions.Pop();
            }

            if (labels.TryGetValue(reader.BaseStream.Position, out var label))
            {
                sb.AppendLine($"{label}:");
            }

            var opcode = reader.ReadByte();

            if (parseConditions && opcode != 0xFF)
            {
                switch (opcode)
                {
                    case 0xFD: // not
                        negateNextCondition = true;
                        break;

                    case 0xFC: // or
                        if (inOrBlock)
                        {
                            sb.Append(')');
                            inOrBlock = false;
                        }
                        else
                        {
                            if (!isFirstCondition)
                            {
                                sb.Append(" && ");
                            }
                            sb.Append('(');
                            inOrBlock = true;
                            isFirstCondition = true;
                        }
                        break;

                    default:
                        if (!isFirstCondition)
                        {
                            sb.Append(inOrBlock ? " || " : " && ");
                        }

                        switch (opcode)
                        {
                            case 0x0E: // said
                                var numParameters = reader.ReadByte();
                                if (negateNextCondition)
                                {
                                    sb.Append('!');
                                }
                                sb.Append("said(");
                                var first = true;
                                for (var i = 0; i < numParameters; i++)
                                {
                                    var words = wordTokens.Words[reader.ReadUInt16()];
                                    if (!first)
                                    {
                                        sb.Append(", ");
                                    }

                                    sb.Append($"\"{words[0]}\"");
                                    first = false;
                                }
                                sb.Append(')');
                                break;

                            default:
                                var commandDefinition = TestCommandDefinitions.TestCommands[opcode];
                                var command = new LogicCommand { Opcode = opcode };
                                for (var i = 0; i < commandDefinition.ArgumentTypes.Length; i++)
                                {
                                    command.Arguments[i] = reader.ReadByte();
                                }
                                commandDefinition.Disassemble(this, wordTokens, objects, command, negateNextCondition, sb);
                                break;
                        }

                        negateNextCondition = false;
                        isFirstCondition = false;
                        break;
                }
            }
            else
            {
                switch (opcode)
                {
                    case 0xFF: // if
                        if (!parseConditions)
                        {
                            WriteIndent();
                            sb.Append("if (");
                            parseConditions = true;
                            isFirstCondition = true;
                        }
                        else
                        {
                            sb.AppendLine(") {");
                            indentLevel++;
                            parseConditions = false;
                            var ifBlockEnd = reader.ReadUInt16();
                            ifBlockEndPositions.Push(reader.BaseStream.Position + ifBlockEnd);
                        }
                        break;

                    case 0xFE: // else or goto
                        var gotoOffset = reader.ReadUInt16();
                        if (ifBlockEndPositions.Count > 0 && 
                            ifBlockEndPositions.Peek() == reader.BaseStream.Position &&
                            gotoOffset < ifBlockEndPositions.Peek())
                        {
                            ifBlockEndPositions.Pop();
                            ifBlockEndPositions.Push(reader.BaseStream.Position + gotoOffset);
                            indentLevel--;
                            WriteIndent();
                            sb.AppendLine("} else {");
                            indentLevel++;
                        }
                        else
                        {
                            WriteIndent();
                            sb.AppendLine($"goto {labels[reader.BaseStream.Position + gotoOffset]:X4};");
                        }
                        break;

                    default:
                        WriteIndent();
                        var commandDefinition = ActionCommandDefinitions.ActionCommands[opcode];
                        var command = new LogicCommand { Opcode = opcode };
                        for (var i = 0; i < commandDefinition.ArgumentTypes.Length; i++)
                        {
                            command.Arguments[i] = reader.ReadByte();
                        }
                        commandDefinition.Disassemble(this, wordTokens, objects, command, false, sb);
                        sb.AppendLine(";");
                        break;
                }
            }
        }

        return sb.ToString();
    }

    private Dictionary<long, string> DiscoverLabels()
    {
        var parseConditions = false;

        var ifBlockEndPositions = new Stack<long>();
        var labels = new HashSet<long>();

        var reader = new BinaryReader(new MemoryStream(Data));
        var endPosition = Header.OffsetToText;

        while (reader.BaseStream.Position < endPosition)
        {
            while (ifBlockEndPositions.Count > 0 && ifBlockEndPositions.Peek() == reader.BaseStream.Position)
            {
                ifBlockEndPositions.Pop();
            }

            var opcode = reader.ReadByte();

            if (parseConditions && opcode != 0xFF)
            {
                switch (opcode)
                {
                    case 0xFD: // not
                        break;

                    case 0xFC: // or
                        break;

                    default:
                        switch (opcode)
                        {
                            case 0x0E: // said
                                var numParameters = reader.ReadByte();
                                for (var i = 0; i < numParameters; i++)
                                {
                                    var _ = reader.ReadUInt16();
                                }
                                break;

                            default:
                                var commandDefinition = TestCommandDefinitions.TestCommands[opcode];
                                for (var i = 0; i < commandDefinition.ArgumentTypes.Length; i++)
                                {
                                    var _ = reader.ReadByte();
                                }
                                break;
                        }
                        break;
                }
            }
            else
            {
                switch (opcode)
                {
                    case 0xFF: // if
                        if (!parseConditions)
                        {
                            parseConditions = true;
                        }
                        else
                        {
                            parseConditions = false;
                            var ifBlockEnd = reader.ReadUInt16();
                            ifBlockEndPositions.Push(reader.BaseStream.Position + ifBlockEnd);
                        }
                        break;

                    case 0xFE: // else or goto
                        var gotoOffset = reader.ReadUInt16();
                        if (ifBlockEndPositions.Count > 0 &&
                            ifBlockEndPositions.Peek() == reader.BaseStream.Position &&
                            gotoOffset < ifBlockEndPositions.Peek())
                        {
                            ifBlockEndPositions.Pop();
                            ifBlockEndPositions.Push(reader.BaseStream.Position + gotoOffset);
                        }
                        else
                        {
                            labels.Add(reader.BaseStream.Position + gotoOffset);
                        }
                        break;

                    default:
                        var commandDefinition = ActionCommandDefinitions.ActionCommands[opcode];
                        for (var i = 0; i < commandDefinition.ArgumentTypes.Length; i++)
                        {
                            var _ = reader.ReadByte();
                        }
                        break;
                }
            }
        }

        return labels
            .Order()
            .Select((x, i) => new { Address = x, Label = $"Label{i + 1}" })
            .ToDictionary(x => x.Address, x => x.Label);
    }
}
