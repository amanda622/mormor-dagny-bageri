using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Interfaces;
using Core.Entities;
using System.Linq;

namespace Client.ViewModels;

public partial class SuppliersViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier>? _supplierRepo;
    private readonly MainWindowViewModel? _mainWindowViewModel;

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];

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





