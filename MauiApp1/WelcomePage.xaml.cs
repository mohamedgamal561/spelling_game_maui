namespace MauiApp1;

public partial class WelcomePage : ContentPage
{
	public WelcomePage()
	{
		InitializeComponent();
	}

    private async void OnLetsPlayClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//game");
    }
}