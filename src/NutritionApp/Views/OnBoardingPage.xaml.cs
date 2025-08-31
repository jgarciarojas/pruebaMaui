using System.ComponentModel;
using CommunityToolkit.Maui.Behaviors;
using CommunityToolkit.Maui.Core;
using NutritionApp.Models;

namespace NutritionApp.Views;

public partial class OnBoardingPage : ContentPage
{
    private List<OnBoardingItem> _onBoardingItems = new List<OnBoardingItem>(3);

    public List<OnBoardingItem> OnBoardingItems
    {
        get => _onBoardingItems;

        set
        {
            if (_onBoardingItems != value)
            {
                _onBoardingItems = value;
                OnPropertyChanged();
            }
        }
    }

    public OnBoardingPage()
    {
        InitializeComponent();
        BindingContext = this;
        OnBoardingItems.Add(new OnBoardingItem("Get customized weight loss and health diets.", "onboarding1.png",
            string.Empty, string.Empty));
        OnBoardingItems.Add(new OnBoardingItem("Simple steps to a healthier, newer you..", "onboarding2.png",
            string.Empty, string.Empty));
        OnBoardingItems.Add(new OnBoardingItem("Book an appointment for an On-line consultation", "onboarding3.png",
            "onboarding31.png", "onboarding32.png"));
        OnBoardingCarouselView.IndicatorView = IndicatorView;
        // if(Application.Current is not null)
        // {
        //     var rd = Application.Current.Resources.MergedDictionaries.First();
        //     this.Behaviors.Add(new StatusBarBehavior
        //     {
        //         StatusBarColor = (Color)rd["PrimaryBrush"],
        //         StatusBarStyle = StatusBarStyle.DarkContent
        //     });
        // }
    }

    void NextButton_OnClicked(object? sender, EventArgs e)
    {
        if (OnBoardingCarouselView.CurrentItem is OnBoardingItem onBoardingItem)
        {
            int index = OnBoardingItems.IndexOf(onBoardingItem);
            int nextIndex = index + 1;
            if (nextIndex < OnBoardingItems.Count)
            {
                OnBoardingCarouselView.Position = nextIndex;
                OnBoardingCarouselView.Position = index;
                OnBoardingCarouselView.Position = nextIndex;
            }
        }
    }
}