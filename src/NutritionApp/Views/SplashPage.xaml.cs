using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NutritionApp.Views;

public partial class SplashPage : ContentPage
{
    public SplashPage()
    {
        InitializeComponent();
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Animación de aparición
        await Logo.FadeTo(1, 1500, Easing.CubicInOut);

        // Animación de escala
        await Logo.ScaleTo(1.2, 1000, Easing.CubicInOut);
        await Logo.ScaleTo(1, 1000, Easing.CubicInOut);

        // Espera un poco
        await Task.Delay(500);

        // Navegar a la página principal
        Application.Current.MainPage = new AppShell();
    }
}