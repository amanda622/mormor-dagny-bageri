using System;
using Client.Enums;
using Client.Factories;
using Client.ViewModels;
using Core.Interfaces;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Client.Helpers;

public static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection collection)
    {
        collection.AddSingleton<MainWindowViewModel>();
        collection.AddSingleton<PageViewFactory>();
        collection.AddTransient<HomeViewModel>();
        collection.AddTransient<IngredientsViewModel>();
        collection.AddTransient<SuppliersViewModel>();
        collection.AddScoped<IIngredientRepository, IngredientRepository>();
        collection.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        collection.AddSingleton<Func<PageViewsEnum, ViewModelBase>>(c => name => name switch
        {
            PageViewsEnum.Home => c.GetRequiredService<HomeViewModel>(),
            PageViewsEnum.Ingredients => c.GetRequiredService<IngredientsViewModel>(),
            PageViewsEnum.Suppliers => c.GetRequiredService<SuppliersViewModel>(),
            _ => throw new InvalidOperationException()
        });
    }
}
