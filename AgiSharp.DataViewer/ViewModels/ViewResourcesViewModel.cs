using System.Linq;

namespace AgiSharp.DataViewer.ViewModels;

public sealed class ViewResourcesViewModel : ResourcesViewModel
{
    public override string Name => "View";

    public ViewResourcesViewModel(GameData gameData)
        : base(gameData.Directory.ViewEntries.Where(x => !x.IsInvalid).Select(x => new ViewResourceViewModel(x)))
    {
    }
}