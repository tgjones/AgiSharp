using System.Collections.Generic;
using ReactiveUI;

namespace AgiSharp.DataViewer.ViewModels;

public abstract class ResourcesViewModel : CategoryViewModel
{
    private ResourceViewModel? _selectedResource;

    public List<ResourceViewModel> Resources { get; }

    public ResourceViewModel? SelectedResource
    {
        get => _selectedResource;
        set => this.RaiseAndSetIfChanged(ref _selectedResource, value);
    }

    protected ResourcesViewModel(IEnumerable<ResourceViewModel> resources)
    {
        Resources = new List<ResourceViewModel>(resources);

        SelectedResource = Resources[0];
    }
}
