using System.Linq;

namespace AgiSharp.DataViewer.ViewModels;

public sealed class LogicResourcesViewModel : ResourcesViewModel
{
    public override string Name => "Logic";

    public LogicResourcesViewModel(GameData gameData)
        : base(gameData.Directory.LogicEntries.Where(x => !x.IsInvalid).Select(x => new LogicResourceViewModel(gameData, x)))
    {
    }
}
