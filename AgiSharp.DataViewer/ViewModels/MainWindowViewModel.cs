using System.Collections.Generic;
using ReactiveUI;

namespace AgiSharp.DataViewer.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private CategoryViewModel? _selectedCategory;

    public List<CategoryViewModel> Categories { get; }

    public CategoryViewModel? SelectedCategory
    {
        get => _selectedCategory;
        set => this.RaiseAndSetIfChanged(ref _selectedCategory, value);
    }

    public MainWindowViewModel()
    {
        var gameData = new GameData(@"C:\Program Files (x86)\GOG Galaxy\Games\Kings Quest 3");

        Categories = new List<CategoryViewModel>
        {
            new LogicResourcesViewModel(gameData),
            new PictureResourcesViewModel(gameData),
            new ViewResourcesViewModel(gameData),
        };

        SelectedCategory = Categories[0];
    }
}