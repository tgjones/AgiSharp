using System.Text;
using static AgiSharp.Logic.TestCommandImplementations;

namespace AgiSharp.Logic;

public static class TestCommandDefinitions
{
    public static unsafe readonly CommandDefinition[] TestCommands =
    {
        new CommandDefinition("<dummy>", EvaluatePlaceholder),
        new CommandDefinition("equaln", EvaluatePlaceholder, ArgumentType.Variable, ArgumentType.Number)
        { 
            CustomDisassembler = (in LogicCommand command, bool negateCondition, StringBuilder builder) =>
            {
                builder.Append($"v{command.Arguments[0]} {(negateCondition ? "!=" : "==")} {command.Arguments[1]}");
            }
        },
        new CommandDefinition("equalv", EvaluatePlaceholder, ArgumentType.Variable, ArgumentType.Variable),
        new CommandDefinition("lessn", EvaluatePlaceholder, ArgumentType.Variable, ArgumentType.Number)
        {
            CustomDisassembler = (in LogicCommand command, bool negateCondition, StringBuilder builder) =>
            {
                builder.Append($"v{command.Arguments[0]} {(negateCondition ? ">=" : "<")} {command.Arguments[1]}");
            }
        },
        new CommandDefinition("lessv", EvaluatePlaceholder, ArgumentType.Variable, ArgumentType.Variable)
        {
            CustomDisassembler = (in LogicCommand command, bool negateCondition, StringBuilder builder) =>
            {
                builder.Append($"v{command.Arguments[0]} {(negateCondition ? ">=" : "<")} v{command.Arguments[1]}");
            }
        },
        new CommandDefinition("greatern", EvaluatePlaceholder, ArgumentType.Variable, ArgumentType.Number)
        {
            CustomDisassembler = (in LogicCommand command, bool negateCondition, StringBuilder builder) =>
            {
                builder.Append($"v{command.Arguments[0]} {(negateCondition ? "<=" : ">")} {command.Arguments[1]}");
            }
        },
        new CommandDefinition("greaterv", EvaluatePlaceholder, ArgumentType.Variable, ArgumentType.Variable)
        {
            CustomDisassembler = (in LogicCommand command, bool negateCondition, StringBuilder builder) =>
            {
                builder.Append($"v{command.Arguments[0]} {(negateCondition ? "<=" : ">")} v{command.Arguments[1]}");
            }
        },
        new CommandDefinition("isset", EvaluatePlaceholder, ArgumentType.Flag),
        new CommandDefinition("issetv", EvaluatePlaceholder, ArgumentType.Variable),
        new CommandDefinition("has", EvaluatePlaceholder, ArgumentType.Item),
        new CommandDefinition("obj.in.room", EvaluatePlaceholder, ArgumentType.Item, ArgumentType.Variable),
        new CommandDefinition("posn", EvaluatePlaceholder, ArgumentType.Object, ArgumentType.Number, ArgumentType.Number, ArgumentType.Number, ArgumentType.Number),
        new CommandDefinition("controller", EvaluatePlaceholder, ArgumentType.Code),
        new CommandDefinition("have.key", EvaluatePlaceholder),
        new CommandDefinition("said", EvaluatePlaceholder),
        new CommandDefinition("compare.strings", EvaluatePlaceholder, ArgumentType.String, ArgumentType.String),
        new CommandDefinition("obj.in.box", EvaluatePlaceholder, ArgumentType.Object, ArgumentType.Number, ArgumentType.Number, ArgumentType.Number, ArgumentType.Number),
        new CommandDefinition("center.posn", EvaluatePlaceholder, ArgumentType.Object, ArgumentType.Number, ArgumentType.Number, ArgumentType.Number, ArgumentType.Number),
        new CommandDefinition("right.posn", EvaluatePlaceholder, ArgumentType.Object, ArgumentType.Number, ArgumentType.Number, ArgumentType.Number, ArgumentType.Number),
    };
}
