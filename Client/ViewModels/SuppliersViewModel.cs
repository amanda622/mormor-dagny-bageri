using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Interfaces;
using Core.Entities;
using System.Linq;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class SuppliersViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier>? _supplierRepo;
    private readonly MainWindowViewModel? _mainWindowViewModel;
    private int? _deletingId;

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];
    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string ContactPerson { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string Phone { get; set; } = string.Empty;
        [ObservableProperty]
    public partial string ErrorMessage { get; set; } = string.Empty;

    public SuppliersViewModel()
    {
        PageTitle = "Våra råvaror";
    }

    public SuppliersViewModel(IGenericRepository<Supplier> repo, MainWindowViewModel mainWindowViewModel)
    {
        _mainWindowViewModel = mainWindowViewModel;
        _supplierRepo = repo;
        PageTitle = "Våra råvaror";
        Init();
    }

    [RelayCommand]
    private async Task Save()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage = "Namn måste fyllas i.";
            return;
        }
        ErrorMessage = string.Empty;
        var supplier = new Supplier
        {
            Name = Name,
            ContactPerson = ContactPerson,
            Email = Email,
            Phone = Phone
        };

        _supplierRepo!.Add(supplier);
        await _supplierRepo.SaveAllAsync();

        Suppliers.Add(supplier.MapTo());
        ClearForm();
    }

    private void ClearForm()
    {
        Name = string.Empty;
        ContactPerson = string.Empty;
        Email = string.Empty;
        Phone = string.Empty;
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
            var supplier = await _supplierRepo!.FindByIdAsync(_deletingId.Value);
            if (supplier is not null)
            {
                _supplierRepo.Delete(supplier);
                await _supplierRepo.SaveAllAsync();
                await LoadSuppliers();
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

    private async void Init()
    {
        await LoadSuppliers();
    }

    private async Task LoadSuppliers()
    {
        try
        {
            _mainWindowViewModel!.IsBusy = true;
            if (_supplierRepo is not null)
            {
                var suppliers = await _supplierRepo.ListAllAsync();
                Suppliers = new ObservableCollection<SupplierListDto>(suppliers.Select(i => i.MapTo()));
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





