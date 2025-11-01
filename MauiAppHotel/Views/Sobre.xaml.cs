using System.Threading.Tasks;

namespace MauiAppHotel.Views;

public partial class Sobre : ContentPage
{
	public Sobre()
	{
		InitializeComponent();
	}

    private async void Hospedagem_Clicked(object sender, EventArgs e)
    {
		await Navigation.PopAsync();
    }
}