using System.Threading.Tasks;

namespace MauiAppHotel.Views;

public partial class Hospedagem : ContentPage
{
	public Hospedagem()
	{
		InitializeComponent();
	}

    private async void Sobre_Clicked(object sender, EventArgs e)
    {
		await Navigation.PushAsync(new Sobre());
	}
}