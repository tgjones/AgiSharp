using System.Linq;

namespace AgiSharp.DataViewer.ViewModels;

public sealed class PictureResourcesViewModel : ResourcesViewModel
{
    public override string Name => "Picture";

    public PictureResourcesViewModel(GameData gameData)
        : base(gameData.Directory.PictureEntries.Where(x => !x.IsInvalid).Select(x => new PictureResourceViewModel(x)))
    {
    }
}
