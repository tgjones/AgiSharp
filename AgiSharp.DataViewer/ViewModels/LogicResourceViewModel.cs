using AgiSharp.Logic;

namespace AgiSharp.DataViewer.ViewModels;

public sealed class LogicResourceViewModel : ResourceViewModel
{
    private readonly GameData _gameData;
    private readonly DirectoryEntry _entry;
    private string? _disassembly;

    public override string Name => _entry.Name;

    public string Disassembly
    {
        get
        {
            if (_disassembly == null)
            {
                using var reader = _entry.CreateReader();

                var logicResource = new LogicResource(reader);

                _disassembly = logicResource.Disassemble(
                    _gameData.WordTokens,
                    _gameData.Objects);
            }

            return _disassembly;
        }
    }

    public LogicResourceViewModel(GameData gameData, in DirectoryEntry entry)
    {
        _gameData = gameData;
        _entry = entry;
    }
}
