using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Interfaces;
using System.Linq;
using Core.Entities;

namespace Client.ViewModels;

public partial class IngredientsViewModel : ViewModelBase
{
    private readonly IIngredientRepository? _ingredientRepo;
    private readonly MainWindowViewModel? _mainWindowViewModel;
    private readonly IGenericRepository<Ingredient>? _genericIngredientRepo;
    private readonly IGenericRepository<Supplier>? _supplierRepo;
    private string _ingredientId = string.Empty;

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    [ObservableProperty]
    public partial ObservableCollection<IngredientListDto> Ingredients { get; set; } = [];
    [ObservableProperty]
    public partial string ArticleNumber { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string PricePerKg { get; set; } = string.Empty;

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];
    [ObservableProperty]
    public partial SupplierListDto? SelectedSupplier { get; set; }

    public IngredientsViewModel()
    {
        PageTitle = "Våra råvaror";
    }

    public IngredientsViewModel(IIngredientRepository repo,
                                IGenericRepository<Ingredient> genericIngredientRepo,
                                IGenericRepository<Supplier> supplierRepo,
                                MainWindowViewModel mainWindowViewModel)
    {
        _mainWindowViewModel = mainWindowViewModel;
        _ingredientRepo = repo;
        _genericIngredientRepo = genericIngredientRepo;
        _supplierRepo = supplierRepo;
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
    [RelayCommand]
    private async Task Save()
    {
        var ingredient = new Ingredient
        {
            ArticleNumber = ArticleNumber,
            Name = Name,
            PricePerKg = decimal.TryParse(PricePerKg, out var price) ? price : 0,
            SupplierId = SelectedSupplier?.Id
        };
        _genericIngredientRepo!.Add(ingredient);
        await _genericIngredientRepo.SaveAllAsync();
        await LoadIngredients();
        ClearForm();
    }

    private void ClearForm()
    {
        ArticleNumber = string.Empty;
        Name = string.Empty;
        PricePerKg = string.Empty;
        SelectedSupplier = null;
    }
    private async void Init()
    {
        await LoadIngredients();
        await LoadSuppliers();
    }
    private async Task LoadSuppliers()
    {
        var suppliers = await _supplierRepo!.ListAllAsync();
        Suppliers = new ObservableCollection<SupplierListDto>(suppliers.Select(s => s.MapTo()));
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





