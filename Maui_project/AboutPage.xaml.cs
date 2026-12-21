namespace Maui_project;

public partial class AboutPage : ContentPage
{
    public AboutPage()
    {
        InitializeComponent();
    }

    private async void OnLearnMoreClicked(object sender, EventArgs e)
    {
        await Launcher.Default.OpenAsync("https://learn.microsoft.com/dotnet/maui/");
    }
}