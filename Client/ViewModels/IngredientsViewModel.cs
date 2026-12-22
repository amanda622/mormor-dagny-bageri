using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Interfaces;
using System.Linq;

namespace Client.ViewModels;

public partial class IngredientsViewModel : ViewModelBase
{
    private readonly IIngredientRepository? _ingredientRepo;
    private readonly MainWindowViewModel? _mainWindowViewModel;
    private string _ingredientId = string.Empty;

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    [ObservableProperty]
    public partial ObservableCollection<IngredientListDto> Ingredients { get; set; } = [];

    public IngredientsViewModel()
    {
        PageTitle = "Våra råvaror";
    }

    public IngredientsViewModel(IIngredientRepository repo, MainWindowViewModel mainWindowViewModel)
    {
        _mainWindowViewModel = mainWindowViewModel;
        _ingredientRepo = repo;
        PageTitle = "Våra råvaror";
        Init();
    }

    [RelayCommand]
    private async Task Search()
    {
        Console.WriteLine(SearchValue);
        await LoadIngredients();
    }

    [RelayCommand]
    private async Task Delete(string id)
    {
        try
        {
            _ingredientId = id;
            _mainWindowViewModel!.IsBusy = true;
            ShowDialog = true;
        }
        catch (Exception ex)
        {
            Console.Write(ex.Message);
        }
    }

    [RelayCommand]
    private async Task Confirm()
    {
        ShowDialog = false;
        _mainWindowViewModel!.IsBusy = false;
    }

    [RelayCommand]
    private void Cancel()
    {
        Console.WriteLine("Jasååå, du ångrar dig, fegis!");
        ShowDialog = false;
        _mainWindowViewModel!.IsBusy = false;
    }

    [RelayCommand]
    private async Task Edit(int id)
    {
        var ingredient = await _ingredientRepo!.FindByIdAsync(id);
        if (ingredient is not null)
        {
            Console.WriteLine(ingredient.Name);
        }
        else
        {
            Console.WriteLine("Hittade inget!!!");
        }
    }

    private async void Init()
    {
        await LoadIngredients();
    }

    private async Task LoadIngredients()
    {
        try
        {
            _mainWindowViewModel!.IsBusy = true;
            if (_ingredientRepo is not null)
            {
                var ingredients = await _ingredientRepo.ListAllAsync();
                Ingredients = new ObservableCollection<IngredientListDto>(ingredients.Select(i => i.MapTo()));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            _mainWindowViewModel!.IsBusy = false;
        }
    }
}





