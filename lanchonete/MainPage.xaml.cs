using System.Threading.Tasks;
using lanchonete.Views;

namespace lanchonete
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
        {
            await DisplayAlert("Toque", "Você clicou nessa label ", "OK");
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new TelaInicial());
        }
    }
}
