namespace MauiAppHotel
{
	public partial class App : Application
	{
		public App()
		{
			InitializeComponent();

			// Set your startup page here
			MainPage = new NavigationPage(new Views.Hospedagem());
		}

		protected override Window CreateWindow(IActivationState? activationState)
		{
			var window = base.CreateWindow(activationState);
			window.Width = 400;
			window.Height = 600;

			return window;
		}
	}
}
