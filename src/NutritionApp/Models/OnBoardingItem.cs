namespace NutritionApp.Models;

public class OnBoardingItem
{
    private string _title = "Simple";
    private string _subTitle = "Bite";
    private string _text;
    private string _backgroundSource;
    private string _topBackgroundSource;
    private string _aditionalImage;

    /// <summary>
    /// Title and SubTitle of the onboarding
    /// </summary>
    public string Title => _title;
    public string SubTitle => _subTitle;
    /// <summary>
    /// Text in the bottom
    /// </summary>
    public string Text => _text;
    /// <summary>
    /// Image background
    /// </summary>
    public string BackgroundSource => _backgroundSource;
    public string TopBackgroundSource => _topBackgroundSource;
    public string AditionalImage => _aditionalImage;

    public OnBoardingItem(string text, string backgroundSource, string topBackgroundSource, string aditionalImage)
    {
        _text = text;
        _backgroundSource = backgroundSource;
        if(!string.IsNullOrWhiteSpace(topBackgroundSource))
        {
            _topBackgroundSource = topBackgroundSource;
        }
        if(!string.IsNullOrWhiteSpace(aditionalImage))
        {
            _aditionalImage = aditionalImage;
        }
    }
}