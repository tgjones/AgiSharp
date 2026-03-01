using System.Text;

namespace AgiSharp.Logic;

public readonly struct CommandDefinition
{
    public readonly string Name;

    public readonly TestCommandDelegate? TestImplementation;
    public readonly ActionCommandDelegate? ActionImplementation;

    public readonly ArgumentType[] ArgumentTypes;

    public CommandDefinitionDisassemblerDelegate? CustomDisassembler { get; init; }

    public CommandDefinition(string name, TestCommandDelegate implementation, params ArgumentType[] argumentTypes)
    {
        Name = name;
        TestImplementation = implementation;
        ActionImplementation = null;
        ArgumentTypes = argumentTypes;
        CustomDisassembler = null;
    }

    public CommandDefinition(string name, ActionCommandDelegate implementation, params ArgumentType[] argumentTypes)
    {
        Name = name;
        TestImplementation = null;
        ActionImplementation = implementation;
        ArgumentTypes = argumentTypes;
        CustomDisassembler = null;
    }

    public unsafe void Disassemble(
        LogicResource logicResource,
        WordTokensFile wordTokens,
        ObjectsFile objects,
        in LogicCommand command, 
        bool negateCondition, 
        StringBuilder builder)
    {
        if (CustomDisassembler != null)
        {
            CustomDisassembler(command, negateCondition, builder);
        }
        else
        {
            if (negateCondition)
            {
                builder.Append('!');
            }

            builder.Append($"{Name}(");

            for (var i = 0; i < ArgumentTypes.Length; i++)
            {
                if (i > 0)
                {
                    builder.Append(", ");
                }

                var argument = command.Arguments[i];

                builder.Append(ArgumentTypes[i] switch
                {
                    ArgumentType.Variable => $"v{argument}",
                    ArgumentType.Number => $"{argument}",
                    ArgumentType.Flag => $"f{argument}",
                    ArgumentType.Object => $"o{argument}",
                    ArgumentType.Message => $"\"{logicResource.GetMessageString(argument).ReplaceLineEndings("\\n").Replace("\"", "\\\"", StringComparison.InvariantCulture)}\"",
                    ArgumentType.Code => $"c{argument}",
                    ArgumentType.Item => $"\"{Encoding.ASCII.GetString(objects.GetItem(argument).Name)}\"",
                    ArgumentType.String => $"s{argument}",
                    ArgumentType.Word => $"\"{wordTokens.Words[argument][0]}\"",
                    _ => throw new InvalidOperationException(),
                });
            }

            builder.Append(')');
        }
    }
}

public delegate bool TestCommandDelegate(
    in LogicCommand command,
    ExecutionContext context);

public delegate void ActionCommandDelegate(
    LogicCommand command,
    ExecutionContext context);

public delegate void CommandDefinitionDisassemblerDelegate(
    in LogicCommand command,
    bool negateCondition,
    StringBuilder builder);