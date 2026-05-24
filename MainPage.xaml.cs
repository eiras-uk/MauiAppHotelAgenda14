namespace MauiAppHotel
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }

        // --- O CÓDIGO NOVO ---
        private async void QuandoClicarNoBotaoSobre(object sender, EventArgs e)
        {
            // tela nova  ---
            await Navigation.PushAsync(new NewPage1());
        }
        // --- O CÓDIGO NOVO TERMINA AQUI ---
    }
}