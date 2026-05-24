using System;

namespace MauiAppHotel
{
    public partial class NewPage1 : ContentPage
    {
        public NewPage1()
        {
            InitializeComponent();
        }

        // Aqui está o botão --
        private async void QuandoClicarNoBotaoVoltar(object sender, EventArgs e)
        {
            // Essa linha avisa o celular para fechar a tela atual e voltar --
            await Navigation.PopAsync();
        }
    }
}