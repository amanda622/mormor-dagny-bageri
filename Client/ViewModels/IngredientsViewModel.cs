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
    private int? _deletingId;
    private int? _editingId;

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
    [ObservableProperty]
    public partial string ErrorMessage { get; set; } = string.Empty;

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
    private void Delete(int id)
    {
        _deletingId = id;
        _mainWindowViewModel!.IsBusy = true;
        ShowDialog = true;
    }

    [RelayCommand]
    private async Task Confirm()
    {
        if (_deletingId is not null)
        {
            var ingredient = await _genericIngredientRepo!.FindByIdAsync(_deletingId.Value);
            if (ingredient is not null)
            {
                _genericIngredientRepo.Delete(ingredient);
                await _genericIngredientRepo.SaveAllAsync();
                await LoadIngredients();
            }
        }
        CloseDialog();
    }

    [RelayCommand]
    private void Cancel() => CloseDialog();

    private void CloseDialog()
    {
        _deletingId = null;
        ShowDialog = false;
        _mainWindowViewModel!.IsBusy = false;
    }
    
    [RelayCommand]
    private async Task Edit(int id)
    {
        var ingredient = await _ingredientRepo!.FindByIdAsync(id);
        if (ingredient is null) return;

        _editingId = ingredient.Id;
        ArticleNumber = ingredient.ArticleNumber;
        Name = ingredient.Name;
        PricePerKg = ingredient.PricePerKg.ToString();
        SelectedSupplier = Suppliers.FirstOrDefault(s => s.Id == ingredient.SupplierId);
    }

    [RelayCommand]
    private async Task Save()
    {
        if (string.IsNullOrWhiteSpace(ArticleNumber) || string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage = "Artikelnr och namn måste fyllas i.";
            return;
        }
        if (!decimal.TryParse(PricePerKg, out var price) || price < 0)
        {
            ErrorMessage = "Priset måste vara ett tal, t.ex. 12,50.";
            return;
        }
        if (Ingredients.Any(i => i.ArticleNumber == ArticleNumber && i.Id != _editingId))
        {
            ErrorMessage = "Artikelnumret finns redan.";
            return;
        }
        ErrorMessage = string.Empty;
        if (_editingId is null)
        {
            var ingredient = new Ingredient
            {
                ArticleNumber = ArticleNumber,
                Name = Name,
                PricePerKg = price,
                SupplierId = SelectedSupplier?.Id
            };
            _genericIngredientRepo!.Add(ingredient);
        }
        else
        {
            var ingredient = await _genericIngredientRepo!.FindByIdAsync(_editingId.Value);
            if (ingredient is null) return;

            ingredient.ArticleNumber = ArticleNumber;
            ingredient.Name = Name;
            ingredient.PricePerKg = price;
            ingredient.SupplierId = SelectedSupplier?.Id;
            _genericIngredientRepo.Update(ingredient);
        }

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
        _editingId = null;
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





